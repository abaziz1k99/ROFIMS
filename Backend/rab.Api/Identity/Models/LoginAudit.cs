#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Models
{
    public class LoginAudit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(256)]
        public string AttemptedEmail { get; set; }

        [Required]
        public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Failure reason: None, UserNotFound, InvalidPassword, AccountLockedOut, EmailNotConfirmed
        /// </summary>
        [StringLength(50)]
        public string FailureReason { get; set; }

        [StringLength(50)]
        public string IpAddress { get; set; }

        [StringLength(50)]
        public string MacAddress { get; set; }

        [StringLength(500)]
        public string UserAgent { get; set; }

        /// <summary>
        /// The UserId of the user if found (null when user not found)
        /// </summary>
        [StringLength(450)]
        public string UserId { get; set; }
    }
}
