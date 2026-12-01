#nullable disable
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

public partial class MovementLetterNumberConfig
{
    [Key]
    public int ConfigId { get; set; }

    // Owning RAB unit (CommonCode.CodeId where CodeType = 'RabUnit').
    // NULL = global fallback config used when the issuing unit has none of its own.
    public int? RABUnitId { get; set; }

    // Enum: CC = 1, MO = 2, Article47Handover = 3, Article47Takeover = 4
    public int MoveOrderType { get; set; }

    [StringLength(50)]
    public string Prefix { get; set; }

    [StringLength(100)]
    public string PrefixBN { get; set; }

    public int StartNumber { get; set; }

    // Width the sequence is zero-padded to, taken from how the user typed the
    // Start Number: "001" → 3, "00001" → 5, "0001000" → 7. 0 = no padding
    // (legacy rows). Numbers wider than the padding are printed in full.
    public int NumberPadding { get; set; }

    public int CurrentNumber { get; set; }

    // Year the sequence is currently running in. When a movement is raised in a
    // later year the sequence resets to StartNumber and this is stamped forward.
    public int CurrentYear { get; set; }

    public int CurrentMonth { get; set; }

    public bool IncludeDateInNumber { get; set; }

    // Contact telephone of the issuing unit, printed on the movement letter.
    // Free text so extensions / multiple numbers ("9012345, Ext-201") fit.
    [StringLength(50)]
    public string TelephoneNo { get; set; }

    // Fallback configuration for this MoveOrderType: used when the issuing unit has
    // no configuration of its own. At most one row per MoveOrderType may carry it
    // (filtered unique index UQ_MovementLetterNumberConfig_Default); saving a new
    // default clears the previous one.
    public bool IsDefault { get; set; }

    public bool Status { get; set; } = true;

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string CreatedBy { get; set; } = null!;

    public DateTimeOffset CreatedDate { get; set; }

    [Required]
    [StringLength(100)]
    [Unicode(false)]
    public string LastUpdatedBy { get; set; } = null!;

    public DateTimeOffset Lastupdate { get; set; }
}
