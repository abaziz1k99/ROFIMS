#nullable disable
namespace ViewModels
{
    /// <summary>
    /// Result of a member-access check: whether the current user may view a given
    /// employee, and (when denied) a short human-readable reason for the UI toast.
    /// </summary>
    public class MemberAccessResultDto
    {
        public bool Accessible { get; set; }
        public string? Reason { get; set; }
    }
}
