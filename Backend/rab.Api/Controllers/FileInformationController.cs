using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using rab.Models;

namespace Controllers
{
    [Authorize(AuthenticationSchemes = "Bearer")]
    [Route("rab/api/[controller]/[action]")]
    [ApiController]
    public class FileInformationController : ControllerBase
    {
        private readonly Entity _db;
        private readonly IConfiguration _configuration;

        public FileInformationController(Entity db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        /// <summary>
        /// Upload a file: stores it under the path from appsettings (FileStorage:FilePath) and inserts a FileInformation record.
        /// Returns fileId and fileName for use in EmployeeInfo.FilesReferences JSON.
        /// </summary>
        /// <param name="file">The uploaded file.</param>
        /// <param name="fileName">Display name kept in FileInformation.FileName (what the UI lists and downloads as). Defaults to the uploaded file name.</param>
        /// <param name="owner">Owner tag embedded in the on-disk name — the member's RAB ID where known, otherwise EMP&lt;employeeId&gt;. Defaults to NORABID.</param>
        [HttpPost]
        [RequestSizeLimit(50 * 1024 * 1024)] // 50 MB
        public async Task<ActionResult<UploadFileResult>> Upload([FromForm] IFormFile file, [FromForm] string fileName = null, [FromForm] string owner = null)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file or empty file.");

            var basePath = _configuration["FileStorage:FilePath"] ?? "D:\\RFiles";
            if (string.IsNullOrWhiteSpace(basePath))
                return StatusCode(500, "FileStorage:FilePath is not configured.");

            if (!Directory.Exists(basePath))
                Directory.CreateDirectory(basePath);

            var displayName = !string.IsNullOrWhiteSpace(fileName) ? fileName.Trim() : file.FileName;

            var extension = Path.GetExtension(file.FileName).TrimStart('.');
            // Every upload is stored as <name>_<owner>_<guid>.<ext> e.g. Appointment Letter_12345_ab12..cd.pdf,
            // so the file is recognisable on disk and still unique. FileInformation.FileName keeps the plain label.
            var safeFileName = $"{BuildFileNameBase(displayName, file.FileName, owner)}_{Guid.NewGuid():N}" +
                               (string.IsNullOrEmpty(extension) ? string.Empty : $".{extension}");
            var fullPath = Path.Combine(basePath, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var now = DateTimeOffset.UtcNow;
            var record = new FileInformation
            {
                FileName = displayName,
                FilePath = fullPath,
                FileSize = file.Length,
                FileType = string.IsNullOrEmpty(extension) ? null : extension,
                CreatedBy = User?.Identity?.Name ?? "system",
                CreatedDate = now,
                LastUpdatedBy = User?.Identity?.Name ?? "system",
                LastUpdate = now
            };

            _db.FileInformation.Add(record);
            await _db.SaveChangesAsync();

            return Ok(new UploadFileResult { FileId = record.FileID, FileName = record.FileName });
        }

        /// <summary>
        /// On-disk name up to the guid: "&lt;display name&gt;_&lt;owner&gt;". The display name is stripped of any path
        /// and extension, has characters illegal in a file name replaced by '_', and is capped so the full path
        /// stays well under the Windows limit. The owner is left off when the name already leads with it — profile
        /// images are named "&lt;RABID&gt;_&lt;timestamp&gt;" by the client and would otherwise repeat the RAB ID.
        /// </summary>
        private static string BuildFileNameBase(string displayName, string uploadedFileName, string owner)
        {
            var candidate = !string.IsNullOrWhiteSpace(displayName) ? displayName : uploadedFileName;
            candidate = Path.GetFileNameWithoutExtension(candidate?.Trim() ?? string.Empty);

            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(candidate.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim('.', ' ');

            if (string.IsNullOrWhiteSpace(cleaned))
                cleaned = "file";
            else if (cleaned.Length > 80)
                cleaned = cleaned.Substring(0, 80).TrimEnd('.', ' ');

            var ownerTag = SanitizeOwner(owner);
            if (cleaned.Equals(ownerTag, StringComparison.OrdinalIgnoreCase) ||
                cleaned.StartsWith(ownerTag + "_", StringComparison.OrdinalIgnoreCase))
            {
                return cleaned;
            }

            return $"{cleaned}_{ownerTag}";
        }

        /// <summary>
        /// Normalises the owner tag embedded in the on-disk name: letters, digits and '-' only,
        /// capped at 40 characters, falling back to NORABID when the caller supplied nothing usable.
        /// </summary>
        private static string SanitizeOwner(string owner)
        {
            if (string.IsNullOrWhiteSpace(owner))
                return "NORABID";

            var cleaned = new string(owner.Trim().Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());

            if (string.IsNullOrWhiteSpace(cleaned))
                return "NORABID";

            return cleaned.Length > 40 ? cleaned.Substring(0, 40) : cleaned;
        }

        /// <summary>
        /// Download a file by FileID. Returns the file from storage with Content-Disposition attachment.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var record = await _db.FileInformation.FindAsync(id);
            if (record == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(record.FilePath) || !System.IO.File.Exists(record.FilePath))
                return NotFound("File not found on disk.");

            var contentType = "application/octet-stream";
            if (!string.IsNullOrWhiteSpace(record.FileType))
            {
                var ext = record.FileType.TrimStart('.').ToLowerInvariant();
                if (ext == "pdf") contentType = "application/pdf";
                else if (ext == "jpg" || ext == "jpeg") contentType = "image/jpeg";
                else if (ext == "png") contentType = "image/png";
            }

            var fileName = !string.IsNullOrWhiteSpace(record.FileName) ? record.FileName : "download";
            return PhysicalFile(record.FilePath, contentType, fileName);
        }

        /// <summary>
        /// Delete a file by FileID. Removes the physical file from disk and the database record.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _db.FileInformation.FindAsync(id);
            if (record == null)
                return NotFound();

            // Delete physical file if it exists
            if (!string.IsNullOrWhiteSpace(record.FilePath) && System.IO.File.Exists(record.FilePath))
            {
                System.IO.File.Delete(record.FilePath);
            }

            _db.FileInformation.Remove(record);
            await _db.SaveChangesAsync();

            return Ok(new { message = "File deleted successfully." });
        }

        /// <summary>
        /// Gets all document references (file name and file id) for an employee from vw_EmployeeDocumentReferences.
        /// Files are stored under FileStorage:FilePath (e.g. C:\RFiles). Use Download/{fileId} to get the file.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EmployeeDocumentReferenceItem>>> GetEmployeeDocumentReferences([FromQuery] int employeeId)
        {
            var list = await _db.VwEmployeeDocumentReferences
                .Where(x => x.EmployeeID == employeeId)
                .OrderBy(x => x.SourceTable)
                .ThenBy(x => x.FileName)
                .ToListAsync();
            return Ok(list);
        }

        /// <summary>
        /// Resolves the profile-photo FileID for a batch of employees in one round trip.
        /// EmployeeInfo.ProfileImages holds a JSON array of refs ([{"FileId":2,"fileName":"..."}]);
        /// this returns only the first ref's FileId per employee so list screens can
        /// render thumbnails without pulling a full profile per row. Employees with no
        /// profile image are omitted from the result.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<List<ProfilePhotoRef>>> GetProfilePhotoRefs([FromBody] List<int> employeeIds)
        {
            if (employeeIds == null || employeeIds.Count == 0)
                return Ok(new List<ProfilePhotoRef>());

            // Guard against an unbounded IN (...) — callers page their lists.
            var ids = employeeIds.Where(id => id > 0).Distinct().Take(500).ToList();
            if (ids.Count == 0)
                return Ok(new List<ProfilePhotoRef>());

            var rows = await _db.EmployeeInfo
                .AsNoTracking()
                .Where(e => ids.Contains(e.EmployeeID) && e.ProfileImages != null && e.ProfileImages != "")
                .Select(e => new { e.EmployeeID, e.ProfileImages })
                .ToListAsync();

            var result = new List<ProfilePhotoRef>(rows.Count);
            foreach (var row in rows)
            {
                var fileId = FirstProfileFileId(row.ProfileImages);
                if (fileId.HasValue)
                    result.Add(new ProfilePhotoRef { EmployeeId = row.EmployeeID, FileId = fileId.Value });
            }
            return Ok(result);
        }

        /// <summary>First FileId in a ProfileImages JSON array, or null when absent/malformed.</summary>
        private static int? FirstProfileFileId(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return null;
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    if (item.ValueKind != System.Text.Json.JsonValueKind.Object) continue;
                    if (!item.TryGetProperty("FileId", out var idEl) &&
                        !item.TryGetProperty("fileId", out idEl)) continue;
                    if (idEl.ValueKind == System.Text.Json.JsonValueKind.Number && idEl.TryGetInt32(out var id) && id > 0)
                        return id;
                    if (idEl.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(idEl.GetString(), out var parsed) && parsed > 0)
                        return parsed;
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // Legacy/hand-edited rows can hold non-JSON text — treat as "no photo".
            }
            return null;
        }
    }

    /// <summary>Employee → profile-photo FileID pair returned by GetProfilePhotoRefs.</summary>
    public class ProfilePhotoRef
    {
        public int EmployeeId { get; set; }
        public int FileId { get; set; }
    }

    public class UploadFileResult
    {
        public int FileId { get; set; }
        public string FileName { get; set; }
    }
}
