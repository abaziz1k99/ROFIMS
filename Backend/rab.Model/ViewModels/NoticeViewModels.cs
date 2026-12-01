using System;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>
    /// Payload for creating/updating a notice. <see cref="RecipientUserIds"/> is
    /// only honored when <see cref="AudienceType"/> is "Specific".
    /// </summary>
    public class NoticeSaveDto
    {
        /// <summary>0 (or null) = insert, &gt;0 = update.</summary>
        public int NoticeId { get; set; }
        public string Topic { get; set; }
        public string Details { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public string AudienceType { get; set; }
        /// <summary>Free-text tags; persisted as a JSON array.</summary>
        public List<string> Tags { get; set; }
        public bool IsComplete { get; set; }
        public List<string> RecipientUserIds { get; set; }
        /// <summary>Attached files as a JSON array of { FileId, fileName }.</summary>
        public string FilesReferences { get; set; }
        /// <summary>When true (default), publishing notifies the audience; when false, the notice is saved silently.</summary>
        public bool SendNotification { get; set; } = true;
    }

    /// <summary>Admin-grid / read projection of a notice.</summary>
    public class NoticeListDto
    {
        public int NoticeId { get; set; }
        public string Topic { get; set; }
        public string Details { get; set; }
        public DateTimeOffset? ExpireDate { get; set; }
        public string AudienceType { get; set; }
        public List<string> Tags { get; set; }
        public bool IsComplete { get; set; }
        public bool IsActive { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string CreatedBy { get; set; }
        /// <summary>Publisher display name (Rank + English name), resolved from CreatedByUserId; falls back to CreatedBy.</summary>
        public string CreatedByName { get; set; }
        public List<string> RecipientUserIds { get; set; }
        /// <summary>Attached files as a JSON array of { FileId, fileName }.</summary>
        public string FilesReferences { get; set; }
    }
}
