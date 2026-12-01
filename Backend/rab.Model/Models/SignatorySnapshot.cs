using System.Text.Json.Serialization;

namespace rab.Models;

/// <summary>
/// Frozen identity of a note-sheet / office-order signatory, captured at the exact
/// moment they sign. Stored as JSON so an approved document's signature blocks
/// (name / rank / appointment, EN + BN) never drift when the employee is later
/// promoted or reassigned.
///
/// Resolution mirrors <c>GetEmployeeBriefProfile</c> (Prefix / MotherOrgRank /
/// AppointmentCategory) so a frozen snapshot equals exactly what the live block
/// would have shown at sign time. NULL until a step is signed — consumers fall
/// back to the live employee record for still-pending steps.
/// </summary>
public class SignatorySnapshot
{
    [JsonPropertyName("employeeId")]    public int EmployeeId { get; set; }
    [JsonPropertyName("rabId")]         public string RabId { get; set; }
    [JsonPropertyName("prefixEN")]      public string PrefixEN { get; set; }
    [JsonPropertyName("prefixBN")]      public string PrefixBN { get; set; }
    [JsonPropertyName("nameEN")]        public string NameEN { get; set; }
    [JsonPropertyName("nameBN")]        public string NameBN { get; set; }
    [JsonPropertyName("rankEN")]        public string RankEN { get; set; }
    [JsonPropertyName("rankBN")]        public string RankBN { get; set; }
    [JsonPropertyName("appointmentEN")] public string AppointmentEN { get; set; }
    [JsonPropertyName("appointmentBN")] public string AppointmentBN { get; set; }
    [JsonPropertyName("snapshotAtUtc")] public DateTimeOffset SnapshotAtUtc { get; set; }
}
