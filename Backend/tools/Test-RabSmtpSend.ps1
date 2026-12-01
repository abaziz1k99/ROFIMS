<#
    Test-RabSmtpSend.ps1
    Run this ON THE SERVER PC that hosts the ROFIMS API.

    Companion to Test-RabSmtp.ps1. Where that script probes what the relay SUPPORTS,
    this one proves the settings the API actually uses can DELIVER a message - it
    performs the same conversation MailKit will perform at runtime:

        connect -> EHLO -> (STARTTLS if offered) -> AUTH LOGIN -> MAIL FROM -> RCPT TO
                -> DATA (real HTML body) -> QUIT

    Settings are read from rab.Api\appsettings.json when that file can be found, so
    this tests the REAL configuration rather than a copy of it. When the file is not
    present (e.g. running from C:\DbBackups on the server), the verified defaults for
    the RAB relay are used instead and the script says so.

    The mailbox password is NOT stored in this file. It is taken from the
    SmtpSettings__Password environment variable, from -Password, or by secure prompt.

    Usage:
      # send to the service mailbox itself - always an internal address, so it should pass
      powershell -ExecutionPolicy Bypass -File .\Test-RabSmtpSend.ps1

      # send to a specific recipient
      powershell -ExecutionPolicy Bypass -File .\Test-RabSmtpSend.ps1 -To someone@rab.gov.bd

      # point at an explicit appsettings.json
      powershell -ExecutionPolicy Bypass -File .\Test-RabSmtpSend.ps1 -AppSettings C:\inetpub\rofims\appsettings.json
#>

param(
    [string]$To          = 'rofims@rab.gov.bd',
    [string]$AppSettings = '',
    [string]$Password    = $env:SmtpSettings__Password,

    # Fallbacks used only when appsettings.json cannot be located.
    [string]$SmtpHost    = '192.168.10.35',
    [int]   $Port        = 25,
    [string]$SecureMode  = 'Auto',
    [string]$SenderName  = 'RAB',
    [string]$SenderMail  = 'rofims@rab.gov.bd',
    [string]$Username    = 'rofims@rab.gov.bd',
    [int]   $TimeoutSec  = 30
)

$ErrorActionPreference = 'Continue'

function Write-Head($t) { Write-Host ""; Write-Host "=== $t ===" -ForegroundColor Cyan }
function Write-Ok  ($t) { Write-Host "  [OK]   $t" -ForegroundColor Green }
function Write-Bad ($t) { Write-Host "  [FAIL] $t" -ForegroundColor Red }
function Write-Inf ($t) { Write-Host "  [info] $t" -ForegroundColor Gray }

# ------------------------------------------------------- load real config if present
Write-Head "0. Configuration source"

if ([string]::IsNullOrEmpty($AppSettings)) {
    # Try the repo layout (tools\ sits next to rab.Api\) then a couple of common deploy paths.
    $candidates = @(
        (Join-Path $PSScriptRoot '..\rab.Api\appsettings.json'),
        (Join-Path $PSScriptRoot 'appsettings.json')
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) { $AppSettings = (Resolve-Path $c).Path; break }
    }
}

if ($AppSettings -and (Test-Path $AppSettings)) {
    try {
        # appsettings.json carries // comments, which ASP.NET tolerates but ConvertFrom-Json
        # does not - drop whole-line comments before parsing.
        $lines  = Get-Content $AppSettings | Where-Object { $_.TrimStart() -notmatch '^//' }
        $config = ($lines -join "`n") | ConvertFrom-Json
        $s      = $config.SmtpSettings

        if ($null -eq $s) { throw "no SmtpSettings section" }

        $SmtpHost   = $s.Server
        $Port       = [int]$s.Port
        $SecureMode = $s.SecureSocketOptions
        $SenderName = $s.SenderName
        $SenderMail = $s.SenderEmail
        $Username   = $s.Username
        if ($s.TimeoutSeconds) { $TimeoutSec = [int]$s.TimeoutSeconds }
        if ([string]::IsNullOrEmpty($Password)) { $Password = $s.Password }

        Write-Ok "Read SmtpSettings from $AppSettings"
    }
    catch {
        Write-Bad "Could not read SmtpSettings from ${AppSettings}: $($_.Exception.Message)"
        Write-Inf "Falling back to the built-in defaults."
    }
}
else {
    Write-Inf "appsettings.json not found - using built-in defaults for the RAB relay."
}

Write-Inf "Server   : ${SmtpHost}:${Port}   (SecureSocketOptions = $SecureMode)"
Write-Inf "From     : $SenderName <$SenderMail>"
Write-Inf "To       : $To"
Write-Inf "Username : $Username"

# Never hardcode the mailbox password here - this file lives in the repo.
if ([string]::IsNullOrEmpty($Password)) {
    $securePassword = Read-Host -Prompt "SMTP password for '$Username'" -AsSecureString
    $Password = [System.Net.NetworkCredential]::new('', $securePassword).Password
}

# ---------------------------------------------------------------- SMTP helpers

# MUST be UTF8Encoding($false), NOT [Text.Encoding]::UTF8 - the latter carries a 3-byte
# preamble that StreamWriter emits on the first write, prefixing the opening EHLO with a
# BOM and earning "500 Syntax error, command unrecognized".
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

function Read-SmtpResponse($reader) {
    $lines = @()
    do {
        $line = $reader.ReadLine()
        if ($null -eq $line) { break }
        $lines += $line
    } while ($line.Length -ge 4 -and $line[3] -eq '-')
    return $lines
}

function Send-SmtpCommand($writer, $reader, $cmd, [switch]$Secret) {
    if ($Secret) { Write-Inf "> <hidden>" } else { Write-Inf "> $cmd" }
    $writer.WriteLine($cmd)
    $resp = Read-SmtpResponse $reader
    foreach ($l in $resp) { Write-Inf "< $l" }
    return ($resp -join ' ')
}

# ------------------------------------------------------------------ 1. connect
Write-Head "1. Connecting to ${SmtpHost}:${Port}"

$client = $null
try {
    $client = New-Object System.Net.Sockets.TcpClient
    $client.ReceiveTimeout = $TimeoutSec * 1000
    $client.SendTimeout    = $TimeoutSec * 1000
    $client.Connect($SmtpHost, $Port)
    Write-Ok "TCP connection established."
}
catch {
    Write-Bad "Cannot reach ${SmtpHost}:${Port} - $($_.Exception.Message)"
    Write-Inf "Run this ON the machine that hosts rab.Api; that host must be on the 192.168.10.x network."
    return
}

$certCallback = [System.Net.Security.RemoteCertificateValidationCallback] {
    param($sender, $certificate, $chain, $sslPolicyErrors)
    $script:capturedErrors = $sslPolicyErrors
    return $true
}
$script:capturedErrors = 'None'

$stream = $client.GetStream()

# SslOnConnect wraps the socket in TLS before any SMTP verb is sent.
if ($SecureMode -eq 'SslOnConnect') {
    try {
        $ssl = New-Object System.Net.Security.SslStream($stream, $false, $certCallback)
        $ssl.AuthenticateAsClient($SmtpHost)
        $stream = $ssl
        Write-Ok "Implicit TLS handshake succeeded (cert errors: $script:capturedErrors)."
    }
    catch {
        Write-Bad "Implicit TLS failed: $($_.Exception.Message)"
        $client.Close(); return
    }
}

$reader = New-Object System.IO.StreamReader($stream, $utf8NoBom)
$writer = New-Object System.IO.StreamWriter($stream, $utf8NoBom)
$writer.AutoFlush = $true
$writer.NewLine   = "`r`n"

foreach ($l in (Read-SmtpResponse $reader)) { Write-Inf "< $l" }

$ehlo = Send-SmtpCommand $writer $reader "EHLO $env:COMPUTERNAME"
if ($ehlo -notmatch '^250') {
    Write-Bad "EHLO was rejected: $ehlo"
    Write-Inf "-> the server never accepted a greeting, so its STARTTLS/AUTH capabilities are unknown."
    Write-Inf "   Everything below would be guesswork. Stopping."
    $client.Close(); return
}

# ------------------------------------------------------- 2. STARTTLS if applicable
if ($SecureMode -in @('Auto', 'StartTls', 'StartTlsWhenAvailable') -and $Port -ne 465) {
    Write-Head "2. STARTTLS"
    if ($ehlo -match 'STARTTLS') {
        Send-SmtpCommand $writer $reader "STARTTLS" | Out-Null
        try {
            $ssl = New-Object System.Net.Security.SslStream($stream, $false, $certCallback)
            $ssl.AuthenticateAsClient($SmtpHost)
            $reader = New-Object System.IO.StreamReader($ssl, $utf8NoBom)
            $writer = New-Object System.IO.StreamWriter($ssl, $utf8NoBom)
            $writer.AutoFlush = $true
            $writer.NewLine   = "`r`n"
            Write-Ok "STARTTLS handshake succeeded (cert errors: $script:capturedErrors)."
            if ($script:capturedErrors -ne 'None') {
                Write-Inf "-> keep AllowInvalidCertificate = true until the issuing CA is trusted here."
            }
            $ehlo = Send-SmtpCommand $writer $reader "EHLO $env:COMPUTERNAME"
        }
        catch {
            Write-Bad "STARTTLS handshake failed: $($_.Exception.Message)"
        }
    }
    elseif ($SecureMode -eq 'StartTls') {
        Write-Bad "SecureSocketOptions is 'StartTls' but the server does not advertise STARTTLS - MailKit would throw here. Use 'Auto'."
        $client.Close(); return
    }
    else {
        Write-Inf "Server does not advertise STARTTLS. 'Auto' continues in PLAINTEXT."
        Write-Inf "-> credentials and message body cross the network unencrypted. Ask RAB to enable STARTTLS on port $Port."
    }
}

# --------------------------------------------------------------------- 3. AUTH
if ($ehlo -match 'AUTH') {
    Write-Head "3. AUTH LOGIN as '$Username'"
    $r = Send-SmtpCommand $writer $reader "AUTH LOGIN"
    if ($r -notmatch '^334') {
        Write-Bad "Server refused AUTH LOGIN."
        $client.Close(); return
    }
    Send-SmtpCommand $writer $reader ([Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($Username))) -Secret | Out-Null
    $r = Send-SmtpCommand $writer $reader ([Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($Password))) -Secret
    if ($r -match '^235') {
        Write-Ok "Authenticated."
    }
    else {
        Write-Bad "Authentication REJECTED: $r"
        Write-Inf "-> check the password, or whether the mailbox password has expired/rotated."
        $client.Close(); return
    }
}
else {
    Write-Inf "Server advertises no AUTH - treating this as an IP-whitelisted relay."
    Write-Inf "-> blank SmtpSettings:Username in appsettings.json so the API skips AuthenticateAsync too."
}

# ---------------------------------------------------------- 4. envelope + body
Write-Head "4. Sending to $To"

$r = Send-SmtpCommand $writer $reader "MAIL FROM:<$SenderMail>"
if ($r -notmatch '^250') {
    Write-Bad "Sender '$SenderMail' rejected: $r"
    Write-Inf "-> the relay may force a different From address."
    $client.Close(); return
}

$r = Send-SmtpCommand $writer $reader "RCPT TO:<$To>"
if ($r -notmatch '^25') {
    Write-Bad "Recipient '$To' REJECTED: $r"
    if ($r -match '554|relay') {
        Write-Inf "-> 'Relay rejected for policy reasons' means this relay only delivers to internal"
        Write-Inf "   domains. Password reset will silently fail for every user with an outside address."
        Write-Inf "   Retry with -To rofims@rab.gov.bd to confirm internal delivery still works."
    }
    Send-SmtpCommand $writer $reader "QUIT" | Out-Null
    $client.Close(); return
}
Write-Ok "Recipient accepted."

$r = Send-SmtpCommand $writer $reader "DATA"
if ($r -notmatch '^354') {
    Write-Bad "Server refused DATA: $r"
    $client.Close(); return
}

$stamp     = Get-Date -Format 'yyyy-MM-dd HH:mm:ss'
$rfcDate   = (Get-Date).ToString('ddd, dd MMM yyyy HH:mm:ss zzz', [System.Globalization.CultureInfo]::InvariantCulture) -replace ':(\d\d)$', '$1'
$messageId = "<$([guid]::NewGuid().ToString('N'))@rab.gov.bd>"

# Mirrors the shape of the real reset mail: HTML body with a token-style box.
$body = @(
    "From: $SenderName <$SenderMail>"
    "To: <$To>"
    "Subject: ROFIMS SMTP delivery test"
    "Date: $rfcDate"
    "Message-ID: $messageId"
    "MIME-Version: 1.0"
    "Content-Type: text/html; charset=utf-8"
    ""
    "<html><body style=""font-family:Arial,sans-serif"">"
    "<h2 style=""color:#0078D4"">ROFIMS mail path works</h2>"
    "<p>This message was sent by <b>Test-RabSmtpSend.ps1</b> at $stamp"
    "using the exact SmtpSettings the ROFIMS API loads at startup.</p>"
    "<p>If you can read this, password-reset mail will reach this address.</p>"
    "<p style=""font-size:12px;color:#888"">Host ${SmtpHost}:${Port} - $SecureMode</p>"
    "</body></html>"
)

foreach ($line in $body) {
    # SMTP dot-stuffing: a lone leading '.' would otherwise terminate the message early.
    if ($line.StartsWith('.')) { $writer.WriteLine('.' + $line) } else { $writer.WriteLine($line) }
}

$r = Send-SmtpCommand $writer $reader "."
if ($r -match '^250') {
    Write-Ok "Message QUEUED by the server."
    Write-Inf "Check the inbox for $To - and the spam folder."
}
else {
    Write-Bad "Server rejected the message: $r"
}

Send-SmtpCommand $writer $reader "QUIT" | Out-Null
$client.Close()

# ------------------------------------------------------------------ 5. summary
Write-Head "SUMMARY"
Write-Inf "A [OK] on 'Message QUEUED' means appsettings.json is correct and the API will send"
Write-Inf "successfully to this recipient. It does NOT prove external addresses work - test"
Write-Inf "those separately, because the relay applies its policy at RCPT TO."
Write-Host ""
