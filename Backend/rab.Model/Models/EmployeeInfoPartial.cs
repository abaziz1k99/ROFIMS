using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace rab.Models;

/// <summary>
/// Hand-maintained additions to the EF-Core-Power-Tools-generated EmployeeInfo.
/// Keep new columns here so the generator can safely regenerate EmployeeInfo.cs.
/// </summary>
public partial class EmployeeInfo
{
    /// <summary>
    /// Canonical phonetic key for FullNameEN, used by Dynamic Search to match
    /// romanization variants (Aziz/Ajij, Karim/Kareem, Khan/Kan, ...). Auto-populated
    /// by the DbContext on save via <see cref="NamePhoneticNormalizer.Normalize(string)"/>.
    /// </summary>
    [StringLength(120)]
    [Unicode(false)]
    public string PhoneticKey { get; set; }
}
