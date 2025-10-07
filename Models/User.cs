using System.ComponentModel.DataAnnotations;

namespace RBACService.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }

    [Required]
    public string Department { get; set; } = string.Empty;
}
