using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DocumentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Accepts a DOCX file, converts it to PDF using LibreOffice, and returns the PDF.
        /// Requires LibreOffice installed on the server.
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB
        public async Task<IActionResult> ConvertToPdf([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided.");

            // Create a unique temp directory for this conversion
            var tempDir = Path.Combine(Path.GetTempPath(), $"docconv_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);

            try
            {
                var docxPath = Path.Combine(tempDir, "input.docx");
                await using (var fs = new FileStream(docxPath, FileMode.Create))
                {
                    await file.CopyToAsync(fs);
                }

                // Find LibreOffice executable
                var soffice = _configuration["LibreOffice:Path"]
                    ?? FindLibreOffice();

                if (string.IsNullOrEmpty(soffice) || !System.IO.File.Exists(soffice))
                    return StatusCode(500, "LibreOffice is not installed or path is not configured. Set LibreOffice:Path in appsettings.json.");

                // Unique user profile per request avoids lock conflicts and speeds up parallel conversions
                var userProfile = $"file:///{tempDir.Replace('\\', '/')}/profile";

                var psi = new ProcessStartInfo
                {
                    FileName = soffice,
                    Arguments = $"-env:UserInstallation=\"{userProfile}\" --headless --norestore --nofirststartwizard --convert-to pdf --outdir \"{tempDir}\" \"{docxPath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null)
                    return StatusCode(500, "Failed to start LibreOffice process.");

                // Bound the wait: a hung soffice.exe must not pile up as an orphaned
                // process holding a worker thread/handles indefinitely.
                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(120)))
                {
                    try
                    {
                        await process.WaitForExitAsync(cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        try { process.Kill(entireProcessTree: true); } catch { /* already gone */ }
                        return StatusCode(504, "LibreOffice conversion timed out.");
                    }
                }

                if (process.ExitCode != 0)
                {
                    var error = await process.StandardError.ReadToEndAsync();
                    return StatusCode(500, $"LibreOffice conversion failed: {error}");
                }

                var pdfPath = Path.Combine(tempDir, "input.pdf");
                if (!System.IO.File.Exists(pdfPath))
                    return StatusCode(500, "PDF output was not generated.");

                // Stream the file straight from disk instead of buffering the whole PDF
                // into a byte[] (which lands on the Large Object Heap and fragments it).
                // Copy to a scratch file outside tempDir so we can still delete tempDir now;
                // FileStream with DeleteOnClose cleans the copy up after the response is sent.
                var responsePath = Path.Combine(Path.GetTempPath(), $"docconv_out_{Guid.NewGuid():N}.pdf");
                System.IO.File.Copy(pdfPath, responsePath);
                var stream = new FileStream(responsePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                    bufferSize: 81920, FileOptions.Asynchronous | FileOptions.DeleteOnClose);
                return File(stream, "application/pdf", "document.pdf");
            }
            finally
            {
                // Cleanup temp files
                try { Directory.Delete(tempDir, true); } catch { /* ignore */ }
            }
        }

        /// <summary>
        /// Auto-detect LibreOffice installation on common Windows paths.
        /// </summary>
        private static string FindLibreOffice()
        {
            var candidates = new[]
            {
                @"C:\Program Files\LibreOffice\program\soffice.exe",
                @"C:\Program Files (x86)\LibreOffice\program\soffice.exe"
            };
            return candidates.FirstOrDefault(System.IO.File.Exists);
        }
    }
}
