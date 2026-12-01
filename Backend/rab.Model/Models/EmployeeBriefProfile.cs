#nullable disable

namespace rab.Models;

public class EmployeeBriefProfile
{
    public int EmployeeID { get; set; }
    public string RabId { get; set; }
    public string NameEN { get; set; }
    public string NameBN { get; set; }
    public string PrefixEN { get; set; }
    public string PrefixBN { get; set; }
    public string RankEN { get; set; }
    public string RankBN { get; set; }
    public string AppointmentEN { get; set; }
    public string AppointmentBN { get; set; }
    public string MobileNo { get; set; }
    public string MobileNoOfficial { get; set; }
    /// <summary>Root mother organisation (Army / Navy / Air Force / …) — drives the Navy "বিএন" rank suffix in signature blocks.</summary>
    public string MotherOrgEN { get; set; }
    public string MotherOrgBN { get; set; }
}
