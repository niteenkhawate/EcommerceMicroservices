namespace IdentityService.Models;

public class RegisterModel
{
    public string Email { get; set; } = default!;

    public string Password { get; set; } = default!;
}