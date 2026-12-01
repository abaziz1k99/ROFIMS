#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace rab.Models;

/// <summary>
/// Read-only projection from vw_BankAccInfoByEmployee.
/// Bank account information per employee: Ser, Bank Name, Branch Name, Account Name, Account Number, Remarks.
/// Query by EmployeeID to get all bank accounts for an employee.
/// </summary>
[Table("vw_BankAccInfoByEmployee")]
public class BankAccInfoByEmployeeView
{
    public int EmployeeID { get; set; }
    public int Ser { get; set; }
    public string BankName { get; set; }
    public string BankNameBN { get; set; }
    public string BranchName { get; set; }
    public string BranchNameBN { get; set; }
    public string AccountName { get; set; }
    public string AccountNameBN { get; set; }
    public string AccountNumber { get; set; }
    public string Remarks { get; set; }
}
