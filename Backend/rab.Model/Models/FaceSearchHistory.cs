using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Audit trail of every face-recognition search performed in ROFIMS.
/// Stores a denormalized snapshot (matched person + the searcher's own
/// name/rank/service id) plus the query image, so the history view needs no
/// further lookups. Populated automatically by EmployeeInfoController.RecognizeFace.
/// </summary>
public partial class FaceSearchHistory
{
    [Key]
    public long FaceSearchHistoryID { get; set; }

    public DateTimeOffset SearchedAt { get; set; }

    /// <summary>The uploaded query image bytes (as received).</summary>
    public byte[] QueryImage { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string QueryImageContentType { get; set; }

    public bool IsMatched { get; set; }

    public double Confidence { get; set; }

    /// <summary>
    /// Optional note describing a non-match outcome — e.g. "No face detected
    /// (low quality image)" for searches the face service rejected with 400.
    /// Null for a normal matched/unmatched recognition.
    /// </summary>
    [StringLength(250)]
    public string Note { get; set; }

    // ---- Matched person snapshot (null when no match) ----
    public int? MatchedEmployeeId { get; set; }

    [StringLength(150)]
    public string MatchedName { get; set; }

    [StringLength(100)]
    public string MatchedRank { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string MatchedServiceId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string MatchedRabId { get; set; }

    // ---- Searcher (logged-in user) snapshot ----
    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string SearchedByUserId { get; set; }

    [StringLength(150)]
    public string SearchedByName { get; set; }

    [StringLength(100)]
    public string SearchedByRank { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SearchedByServiceId { get; set; }
}
