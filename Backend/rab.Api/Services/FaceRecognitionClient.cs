using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace rab.Api.Services
{
    /// <summary>
    /// Strongly-typed proxy to the separate Python Face Recognition API
    /// (FastAPI). The ROFIMS backend forwards employee face images here for
    /// enrollment so the frontend only ever talks to one origin (/rab/api) with
    /// the existing auth. Identity is the ROFIMS EmployeeInfo.EmployeeID (int).
    ///
    /// Configuration lives under the "FaceApi" section of appsettings.json:
    ///   BaseUrl, RequireAuth, Username, Password, MaxImageSizeMB, MaxFilesPerRequest.
    /// When RequireAuth is true a JWT is obtained from POST /token and cached
    /// in-memory until shortly before it expires.
    /// </summary>
    public interface IFaceRecognitionClient
    {
        Task<FaceEnrollResult> EnrollAsync(
            int employeeId,
            IReadOnlyList<FaceImageUpload> files,
            string source,
            CancellationToken ct = default);

        Task<int> GetPhotoCountAsync(int employeeId, CancellationToken ct = default);

        Task<int> DeleteAllAsync(int employeeId, CancellationToken ct = default);

        Task DeletePhotoAsync(int employeeId, string photoId, CancellationToken ct = default);

        Task<FaceRecognizeResult> RecognizeAsync(
            FaceImageUpload image,
            string sourceType,
            CancellationToken ct = default);

        Task<List<FacePhotoInfo>> ListPhotosAsync(int employeeId, CancellationToken ct = default);

        /// <summary>Returns true when the Face API is reachable and healthy.</summary>
        Task<bool> IsHealthyAsync(CancellationToken ct = default);

        Task<(byte[] Bytes, string ContentType)> GetPhotoImageAsync(
            int employeeId, string photoId, CancellationToken ct = default);
    }

    public sealed class FacePhotoInfo
    {
        [JsonPropertyName("photo_id")] public string PhotoId { get; set; }
        [JsonPropertyName("quality_score")] public double QualityScore { get; set; }
        [JsonPropertyName("source")] public string Source { get; set; }
        [JsonPropertyName("created_at")] public string CreatedAt { get; set; }
    }

    /// <summary>A single decoded image to forward to the Face API.</summary>
    public sealed class FaceImageUpload
    {
        public string FileName { get; init; }
        public string ContentType { get; init; }
        public byte[] Bytes { get; init; }
    }

    public sealed class FaceEnrollResult
    {
        [JsonPropertyName("employee_id")] public int EmployeeId { get; set; }
        [JsonPropertyName("photos_enrolled")] public int PhotosEnrolled { get; set; }
        [JsonPropertyName("photos_rejected")] public int PhotosRejected { get; set; }
        [JsonPropertyName("quality_scores")] public List<double> QualityScores { get; set; } = new();
        [JsonPropertyName("results")] public List<FacePhotoResult> Results { get; set; } = new();
    }

    public sealed class FacePhotoResult
    {
        [JsonPropertyName("photo_id")] public string PhotoId { get; set; }
        [JsonPropertyName("filename")] public string FileName { get; set; }
        [JsonPropertyName("quality_score")] public double QualityScore { get; set; }
        [JsonPropertyName("enrolled")] public bool Enrolled { get; set; }
        [JsonPropertyName("reason")] public string Reason { get; set; }
    }

    public sealed class FaceRecognizeResult
    {
        [JsonPropertyName("matched")] public bool Matched { get; set; }
        [JsonPropertyName("employee_id")] public int? EmployeeId { get; set; }
        [JsonPropertyName("confidence")] public double Confidence { get; set; }
        [JsonPropertyName("matched_photo_path")] public string MatchedPhotoPath { get; set; }
        [JsonPropertyName("processing_ms")] public double ProcessingMs { get; set; }
        [JsonPropertyName("threshold")] public double Threshold { get; set; }
        [JsonPropertyName("log_id")] public string LogId { get; set; }
        [JsonPropertyName("candidates")] public List<FaceCandidate> Candidates { get; set; } = new();
    }

    public sealed class FaceCandidate
    {
        [JsonPropertyName("employee_id")] public int? EmployeeId { get; set; }
        [JsonPropertyName("confidence")] public double Confidence { get; set; }
    }

    /// <summary>Raised when the Face API returns a non-success status.</summary>
    public sealed class FaceApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }

        public FaceApiException(HttpStatusCode statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public sealed class FaceRecognitionClient : IFaceRecognitionClient
    {
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        private readonly HttpClient _http;
        private readonly ILogger<FaceRecognitionClient> _logger;

        private readonly bool _requireAuth;
        private readonly string _username;
        private readonly string _password;

        // Cached bearer token for the Face API (refreshed before expiry).
        // STATIC on purpose: this typed HttpClient is registered via AddHttpClient and is
        // therefore TRANSIENT — a new FaceRecognitionClient is built per injection. Holding
        // the token in instance fields meant it was never reused, so we re-authenticated to
        // the FastAPI service on practically every call. A single process-wide token (guarded
        // by the existing static lock) targets one Face API, so sharing it is correct.
        private static readonly SemaphoreSlim TokenLock = new(1, 1);
        private static string _cachedToken;
        private static DateTimeOffset _tokenExpiresAt = DateTimeOffset.MinValue;

        public FaceRecognitionClient(
            HttpClient http,
            IConfiguration config,
            ILogger<FaceRecognitionClient> logger)
        {
            _http = http;
            _logger = logger;

            var section = config.GetSection("FaceApi");
            _requireAuth = section.GetValue("RequireAuth", true);
            _username = section["Username"] ?? "admin";
            _password = section["Password"] ?? string.Empty;
        }

        public async Task<FaceEnrollResult> EnrollAsync(
            int employeeId,
            IReadOnlyList<FaceImageUpload> files,
            string source,
            CancellationToken ct = default)
        {
            using var content = new MultipartFormDataContent();
            foreach (var f in files)
            {
                var part = new ByteArrayContent(f.Bytes);
                part.Headers.ContentType =
                    new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(f.ContentType) ? "application/octet-stream" : f.ContentType);
                // The FastAPI endpoint expects the field name "files".
                content.Add(part, "files", string.IsNullOrWhiteSpace(f.FileName) ? "upload.jpg" : f.FileName);
            }
            content.Add(new StringContent(string.IsNullOrWhiteSpace(source) ? "enrollment" : source), "source");

            using var req = new HttpRequestMessage(HttpMethod.Post, $"/enroll/{employeeId}") { Content = content };
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);

            return await resp.Content.ReadFromJsonAsync<FaceEnrollResult>(JsonOpts, ct)
                   ?? new FaceEnrollResult { EmployeeId = employeeId };
        }

        public async Task<int> GetPhotoCountAsync(int employeeId, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"/employees/{employeeId}");
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            return doc.RootElement.TryGetProperty("photo_count", out var pc) ? pc.GetInt32() : 0;
        }

        public async Task<int> DeleteAllAsync(int employeeId, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Delete, $"/employees/{employeeId}");
            using var resp = await SendAsync(req, ct);

            // 404 = nothing enrolled; treat as "0 removed" rather than an error.
            if (resp.StatusCode == HttpStatusCode.NotFound)
                return 0;
            await EnsureSuccessAsync(resp, ct);

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
            return doc.RootElement.TryGetProperty("faiss_vectors_removed", out var v) ? v.GetInt32() : 0;
        }

        public async Task<FaceRecognizeResult> RecognizeAsync(
            FaceImageUpload image,
            string sourceType,
            CancellationToken ct = default)
        {
            using var content = new MultipartFormDataContent();
            var part = new ByteArrayContent(image.Bytes);
            part.Headers.ContentType =
                new MediaTypeHeaderValue(string.IsNullOrWhiteSpace(image.ContentType) ? "application/octet-stream" : image.ContentType);
            // The FastAPI endpoint expects the field name "file".
            content.Add(part, "file", string.IsNullOrWhiteSpace(image.FileName) ? "query.jpg" : image.FileName);
            content.Add(new StringContent(string.IsNullOrWhiteSpace(sourceType) ? "portal" : sourceType), "source_type");

            using var req = new HttpRequestMessage(HttpMethod.Post, "/recognize") { Content = content };
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);

            return await resp.Content.ReadFromJsonAsync<FaceRecognizeResult>(JsonOpts, ct)
                   ?? new FaceRecognizeResult();
        }

        public async Task DeletePhotoAsync(int employeeId, string photoId, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(
                HttpMethod.Delete, $"/employees/{employeeId}/photos/{photoId}");
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);
        }

        public async Task<List<FacePhotoInfo>> ListPhotosAsync(int employeeId, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"/employees/{employeeId}/photos");
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);

            return await resp.Content.ReadFromJsonAsync<List<FacePhotoInfo>>(JsonOpts, ct)
                   ?? new List<FacePhotoInfo>();
        }

        public async Task<(byte[] Bytes, string ContentType)> GetPhotoImageAsync(
            int employeeId, string photoId, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(
                HttpMethod.Get, $"/employees/{employeeId}/photos/{photoId}/image");
            using var resp = await SendAsync(req, ct);
            await EnsureSuccessAsync(resp, ct);

            var bytes = await resp.Content.ReadAsByteArrayAsync(ct);
            var contentType = resp.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
            return (bytes, contentType);
        }

        public async Task<bool> IsHealthyAsync(CancellationToken ct = default)
        {
            try
            {
                // The FastAPI service exposes an unauthenticated /health endpoint.
                using var req = new HttpRequestMessage(HttpMethod.Get, "/health");
                using var resp = await _http.SendAsync(req, ct);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
            {
                return false;
            }
        }

        // --------------------------------------------------------------- internals
        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            if (_requireAuth)
            {
                var token = await GetTokenAsync(ct);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await _http.SendAsync(req, ct);
        }

        private async Task<string> GetTokenAsync(CancellationToken ct)
        {
            // Fast path: still-valid cached token.
            if (_cachedToken != null && DateTimeOffset.UtcNow < _tokenExpiresAt)
                return _cachedToken;

            await TokenLock.WaitAsync(ct);
            try
            {
                if (_cachedToken != null && DateTimeOffset.UtcNow < _tokenExpiresAt)
                    return _cachedToken;

                using var resp = await _http.PostAsJsonAsync(
                    "/token", new { username = _username, password = _password }, ct);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync(ct);
                    _logger.LogError("Face API /token failed: {Status} {Body}", (int)resp.StatusCode, body);
                    throw new FaceApiException(resp.StatusCode, "Face recognition service authentication failed.");
                }

                using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync(ct));
                var root = doc.RootElement;
                _cachedToken = root.GetProperty("access_token").GetString();
                var expiresIn = root.TryGetProperty("expires_in", out var e) ? e.GetInt32() : 3600;
                // Refresh 60s early to avoid edge-of-expiry races.
                _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(30, expiresIn - 60));
                return _cachedToken;
            }
            finally
            {
                TokenLock.Release();
            }
        }

        private async Task EnsureSuccessAsync(HttpResponseMessage resp, CancellationToken ct)
        {
            if (resp.IsSuccessStatusCode)
                return;

            var body = await resp.Content.ReadAsStringAsync(ct);
            string detail = null;
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("detail", out var d))
                    detail = d.ValueKind == JsonValueKind.String ? d.GetString() : d.ToString();
            }
            catch (JsonException) { /* non-JSON body */ }

            _logger.LogWarning("Face API call failed: {Status} {Body}", (int)resp.StatusCode, body);
            throw new FaceApiException(resp.StatusCode, detail ?? "Face recognition service error.");
        }
    }
}
