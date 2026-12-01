#nullable disable

namespace ViewModels;

/// <summary>
/// Response for Supernumerary Employee Profile API.
/// Top section (core details), 4 address blocks, and relievers (who are relieving this employee).
/// </summary>
public class SupernumeraryEmpProfile
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string RabId { get; set; }
    public string Name { get; set; }
    public string Corps { get; set; }
    public string TypeOfMember { get; set; }
    public string Rank { get; set; }
    public string CorpsName { get; set; }
    public string Trade { get; set; }
    public string MotherOrganization { get; set; }
    public string LastUnit { get; set; }
    public string Location { get; set; }
    public string Appointment { get; set; }
    public string DateOfJoiningInRAB { get; set; }

    public AddressBlock OwnPermanentAddress { get; set; }
    public AddressBlock OwnPresentAddress { get; set; }
    public AddressBlock SpousePermanentAddress { get; set; }
    public AddressBlock SpousePresentAddress { get; set; }

    public bool HasRelievers { get; set; }
    public List<RelieverRow> Relievers { get; set; } = new();

    /// <summary>
    /// Who relieves this employee (RelieverId from EmployeeInfo). Null if not relieved by anyone.
    /// </summary>
    public RelievedByInfo RelievedBy { get; set; }

    /// <summary>
    /// JSON array of profile image ref(s), e.g. [{"FileId":3,"fileName":"photo.png"}]. From EmployeeInfo.ProfileImages.
    /// </summary>
    public string ProfileImages { get; set; }
}

public class RelievedByInfo
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public string Name { get; set; }
    public string WingBattalion { get; set; }
    public string Appointment { get; set; }
}

public class AddressBlock
{
    public string VillageArea { get; set; }
    public string District { get; set; }
    public string PostOffice { get; set; }
    public string Division { get; set; }
    public string UpazilaThana { get; set; }
}

public class RelieverRow
{
    public int EmployeeID { get; set; }
    public string ServiceId { get; set; }
    public string Rank { get; set; }
    public string Corps { get; set; }
    public string Trade { get; set; }
    public string Name { get; set; }
    public string WingBattalion { get; set; }
    public string Appointment { get; set; }
}
