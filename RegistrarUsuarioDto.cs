using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class RegistrarUsuarioDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(8), StringLength(100)]
    public string Senha { get; set; } = string.Empty;
}
