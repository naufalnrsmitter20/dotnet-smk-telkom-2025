using System.ComponentModel.DataAnnotations;

namespace dotnet_smk_telkom_2025.Dtos.Parameters;

public class AuthLoginParameter
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
}