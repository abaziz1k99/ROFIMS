<#
    Test-RabSmtp.ps1
    Run this ON THE SERVER PC that hosts the ROFIMS API.

    Answers, without needing openssl or any extra module:
      - is 192.168.10.35 reachable on 465 / 587 / 25
      - is 465 implicit-SSL or STARTTLS
      - what the TLS certificate is (subject, issuer, dates, name match)
      - what AUTH mechanisms the server advertises
      - whether rofims@rab.gov.bd authenticates, and in which username form
      - whether the server relays to an EXTERNAL recipient (gmail etc.)

    The mailbox password is NOT stored in this file. It is taken from the
    SmtpSettings__Password environment variable (the same one the API reads), from
    -Password, or by secure prompt if neither is set.

    Usage:
      powershell -ExecutionPolicy Bypass -File .\Test-RabSmtp.ps1
      powershell -ExecutionPolicy Bypass -File .\Test-RabSmtp.ps1 -SendTestTo you@gmail.com
#>

param(
    [string]$SmtpHost   = '192.168.10.35',
    [int[]] $Ports      = @(465, 587, 25),
    [string]$Username   = 'rofims@rab.gov.bd',
    [string]$Password   = $env:SmtpSettings__Password,
    [string]$SenderMail = 'rofims@rab.gov.bd',
    [string]$SendTestTo = ''          # set to an EXTERNAL address to test relay
)

$ErrorActionPreference = 'Continue'

# Never hardcode the mailbox password here - this file lives in the repo.
if ([string]::IsNullOrEmpty($Password)) {
    $securePassword = Read-Host -Prompt "SMTP password for '$Username'" -AsSecureString
    $Password = [System.Net.NetworkCredential]::new('', $securePassword).Password
}
if ([string]::IsNullOrEmpty($Password)) {
    Write-Host "No password supplied - AUTH and relay tests will be skipped." -ForegroundColor Yellow
}

function Write-Head($t) { Write-Host ""; Write-Host "=== $t ===" -ForegroundColor Cyan }
function Write-Ok  ($t) { Write-Host "  [OK]   $t" -ForegroundColor Green }
function Write-Bad ($t) { Write-Host "  [FAIL] $t" -ForegroundColor Red }
function Write-Inf ($t) { Write-Host "  [info] $t" -ForegroundColor Gray }

# ---------------------------------------------------------------- SMTP helpers
function Read-SmtpResponse($reader) {
    # SMTP multi-line: "250-CAP" continues, "250 CAP" ends
    $lines = @()
    do {
        $line = $reader.ReadLine()
        if ($null -eq $line) { break }
        $lines += $line
    } while ($line.Length -ge 4 -and $line[3] -eq '-')
    return $lines
}

function Send-SmtpCommand($writer, $reader, $cmd, [switch]$Quiet) {
    if (-not $Quiet) { Write-Inf "> $cmd" }
    $writer.WriteLine($cmd)
    $resp = Read-SmtpResponse $reader
    foreach ($l in $resp) { Write-Inf "< $l" }
    return $resp
}

function Show-Certificate($cert, $chainErrors) {
    $x = [System.Security.Cryptography.X509Certificates.X509Certificate2]$cert
    Write-Inf "Subject : $($x.Subject)"
    Write-Inf "Issuer  : $($x.Issuer)"
    Write-Inf "Valid   : $($x.NotBefore) -> $($x.NotAfter)"
    Write-Inf "Thumb   : $($x.Thumbprint)"
    try {
        $san = ($x.Extensions | Where-Object { $_.Oid.FriendlyName -like '*Subject Alternative Name*' })
        if ($san) { Write-Inf "SAN     : $($san.Format($false))" }
    } catch {}
    if ($chainErrors -eq 'None') {
        Write-Ok "Certificate validates cleanly against this machine's trust store."
    } else {
        Write-Bad "Certificate validation errors: $chainErrors"
        Write-Inf "-> The API will need the issuing CA installed, OR a hostname that matches the cert, OR explicit permission to skip validation."
    }
}

# ------------------------------------------------------------ 1. reachability
Write-Head "1. TCP reachability to $SmtpHost"
Write-Inf "(ping/ICMP is often blocked on mail servers and proves nothing about SMTP - testing real TCP ports instead)"
try {
    $p = Test-Connection -ComputerName $SmtpHost -Count 2 -Quiet -ErrorAction Stop
    if ($p) { Write-Ok  "ICMP ping replies." } else { Write-Inf "ICMP ping does NOT reply (normal - not a problem by itself)." }
} catch { Write-Inf "ICMP ping blocked or unavailable (not a problem by itself)." }

$openPorts = @()
foreach ($port in $Ports) {
    $r = Test-NetConnection -ComputerName $SmtpHost -Port $port -WarningAction SilentlyContinue
    if ($r.TcpTestSucceeded) { Write-Ok "Port $port OPEN"; $openPorts += $port }
    else                     { Write-Bad "Port $port closed / filtered" }
}
if ($openPorts.Count -eq 0) {
    Write-Bad "No SMTP port reachable. Either this host is not on the 192.168.10.x network, or a firewall is blocking it. Stopping."
    return
}

# --------------------------------------------- 2. per-port protocol + cert probe
$results = @{}

foreach ($port in $openPorts) {
    Write-Head "2. Probing $SmtpHost`:$port"
    $client = $null; $ssl = $null; $stream = $null
    try {
        $client = New-Object System.Net.Sockets.TcpClient
        $client.ReceiveTimeout = 15000
        $client.SendTimeout    = 15000
        $client.Connect($SmtpHost, $port)
        $raw = $client.GetStream()

        $chainErrors = 'None'
        $isImplicitTls = $false

        # Try an immediate TLS handshake -> that is what "implicit SSL" (465) means.
        $cb = [System.Net.Security.RemoteCertificateValidationCallback] {
            param($sender, $certificate, $chain, $sslPolicyErrors)
            $script:capturedCert   = $certificate
            $script:capturedErrors = $sslPolicyErrors
            return $true   # accept for DIAGNOSTIC purposes only; we report the errors below
        }
        $script:capturedCert = $null; $script:capturedErrors = 'None'

        $probe = New-Object System.Net.Security.SslStream($raw, $false, $cb)
        try {
            $probe.AuthenticateAsClient($SmtpHost)
            $isImplicitTls = $true
            $stream = $probe
            Write-Ok "Port $port speaks IMPLICIT TLS/SSL on connect (SslOnConnect)."
            Show-Certificate $script:capturedCert $script:capturedErrors
        } catch {
            # Not implicit TLS - reconnect in plaintext and look for STARTTLS
            $probe.Dispose(); $client.Close()
            $client = New-Object System.Net.Sockets.TcpClient
            $client.ReceiveTimeout = 15000; $client.SendTimeout = 15000
            $client.Connect($SmtpHost, $port)
            $raw = $client.GetStream()
            $stream = $raw
            Write-Inf "Port $port is NOT implicit TLS - plaintext greeting expected (STARTTLS style)."
        }

        $reader = New-Object System.IO.StreamReader($stream, [System.Text.Encoding]::ASCII)
        $writer = New-Object System.IO.StreamWriter($stream, [System.Text.Encoding]::ASCII)
        $writer.AutoFlush = $true
        $writer.NewLine = "`r`n"

        $banner = Read-SmtpResponse $reader
        foreach ($l in $banner) { Write-Inf "< $l" }

        $ehlo = Send-SmtpCommand $writer $reader "EHLO $env:COMPUTERNAME"
        $caps = $ehlo -join "`n"

        $hasStartTls = $caps -match 'STARTTLS'
        $authLine    = ($ehlo | Where-Object { $_ -match 'AUTH' }) -join ' '

        if (-not $isImplicitTls -and $hasStartTls) {
            Write-Ok "Port $port advertises STARTTLS."
            Send-SmtpCommand $writer $reader "STARTTLS" | Out-Null
            $script:capturedCert = $null; $script:capturedErrors = 'None'
            $ssl = New-Object System.Net.Security.SslStream($stream, $false, $cb)
            $ssl.AuthenticateAsClient($SmtpHost)
            Write-Ok "STARTTLS handshake succeeded."
            Show-Certificate $script:capturedCert $script:capturedErrors
            $reader = New-Object System.IO.StreamReader($ssl, [System.Text.Encoding]::ASCII)
            $writer = New-Object System.IO.StreamWriter($ssl, [System.Text.Encoding]::ASCII)
            $writer.AutoFlush = $true; $writer.NewLine = "`r`n"
            $ehlo = Send-SmtpCommand $writer $reader "EHLO $env:COMPUTERNAME"
            $authLine = (($ehlo | Where-Object { $_ -match 'AUTH' }) -join ' ')
        }

        if ($authLine) { Write-Ok "AUTH advertised: $authLine" }
        else           { Write-Inf "No AUTH advertised -> this relay is probably IP-whitelisted, not credential-based." }

        $results[$port] = [pscustomobject]@{
            Port        = $port
            ImplicitTls = $isImplicitTls
            StartTls    = [bool]$hasStartTls
            Auth        = $authLine
            CertErrors  = $script:capturedErrors
            Writer      = $writer
            Reader      = $reader
            Client      = $client
        }

        # ------------------------------------------------ 3. AUTH LOGIN attempt
        if ($authLine -match 'LOGIN' -and -not [string]::IsNullOrEmpty($Password)) {
            Write-Head "3. AUTH LOGIN test on port $port"
            $userForms = @($Username)
            if ($Username -like '*@*') { $userForms += $Username.Split('@')[0] }   # also try bare 'rofims'

            $authOk = $false
            foreach ($u in $userForms) {
                Write-Inf "Trying username form: '$u'"
                $r1 = Send-SmtpCommand $writer $reader "AUTH LOGIN" -Quiet
                if ($r1 -join '' -notmatch '^334') { Write-Bad "Server refused AUTH LOGIN: $($r1 -join ' ')"; break }
                $b64u = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes($u))
                $r2 = Send-SmtpCommand $writer $reader $b64u -Quiet
                $b64p = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes($Password))
                $r3 = Send-SmtpCommand $writer $reader $b64p -Quiet
                if (($r3 -join '') -match '^235') {
                    Write-Ok "AUTHENTICATED as '$u'  <-- use THIS username form in appsettings"
                    $authOk = $true
                    $results[$port] | Add-Member -NotePropertyName WorkingUsername -NotePropertyValue $u -Force
                    break
                } else {
                    Write-Bad "Rejected for '$u': $($r3 -join ' ')"
                }
            }
            if (-not $authOk) { Write-Bad "No username form authenticated. Password may be wrong/expired, or AUTH is disabled for this account." }

            # --------------------------------------- 4. relay + From-address test
            if ($authOk -and $SendTestTo) {
                Write-Head "4. Relay test on port $port  -> $SendTestTo"
                $rf = Send-SmtpCommand $writer $reader "MAIL FROM:<$SenderMail>"
                if (($rf -join '') -notmatch '^250') {
                    Write-Bad "Server rejected the From address '$SenderMail'. It may force a different sender."
                } else {
                    $rt = Send-SmtpCommand $writer $reader "RCPT TO:<$SendTestTo>"
                    if (($rt -join '') -match '^25') {
                        Write-Ok "Recipient ACCEPTED. External relay looks permitted."
                        Send-SmtpCommand $writer $reader "DATA" | Out-Null
                        $writer.WriteLine("From: ROFIMS <$SenderMail>")
                        $writer.WriteLine("To: <$SendTestTo>")
                        $writer.WriteLine("Subject: ROFIMS SMTP connectivity test")
                        $writer.WriteLine("")
                        $writer.WriteLine("If you received this, the ROFIMS password-reset mail path works.")
                        $rd = Send-SmtpCommand $writer $reader "."
                        if (($rd -join '') -match '^250') { Write-Ok "Message QUEUED. Check the inbox AND the spam folder." }
                        else { Write-Bad "Send rejected: $($rd -join ' ')" }
                    } else {
                        Write-Bad "Recipient REJECTED: $($rt -join ' ')"
                        Write-Inf "-> This relay likely refuses external domains. Password reset will fail for any user without an @rab.gov.bd address."
                    }
                }
            }
        }

        Send-SmtpCommand $writer $reader "QUIT" -Quiet | Out-Null
    }
    catch {
        Write-Bad "Port $port probe failed: $($_.Exception.Message)"
    }
    finally {
        if ($client) { $client.Close() }
    }
}

# ----------------------------------------------------------------- 5. summary
Write-Head "SUMMARY"
foreach ($k in ($results.Keys | Sort-Object)) {
    $r = $results[$k]
    $mode = if ($r.ImplicitTls) { 'SslOnConnect (implicit)' } elseif ($r.StartTls) { 'StartTls' } else { 'None (plaintext)' }
    Write-Host ("  Port {0,-4} | TLS: {1,-24} | Cert: {2,-28} | Auth: {3}" -f `
        $r.Port, $mode, $r.CertErrors, ($(if ($r.WorkingUsername) { "OK as '$($r.WorkingUsername)'" } else { 'not authenticated' })))
}
Write-Host ""
Write-Host "  Still must be ASKED (not detectable from here):" -ForegroundColor Yellow
Write-Host "    - send rate limits / throttling per hour" -ForegroundColor Yellow
Write-Host "    - whether the mailbox password expires or rotates" -ForegroundColor Yellow
Write-Host ""
