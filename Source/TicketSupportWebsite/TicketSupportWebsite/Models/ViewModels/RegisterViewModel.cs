using System.ComponentModel.DataAnnotations;

public class RegisterViewModel
{
    [Required] public string FullName { get; set; } = null!;
    [Required, EmailAddress] public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    [Required, DataType(DataType.Password)] public string Password { get; set; } = null!;
    [Required, Compare("Password")] public string ConfirmPassword { get; set; } = null!;
}