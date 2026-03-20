using System.ComponentModel.DataAnnotations;

namespace BlazorCommandLab.Model;

public sealed class CustomerEditModel
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}