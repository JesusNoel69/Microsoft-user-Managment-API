using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Position { get; set; }
    }
}
