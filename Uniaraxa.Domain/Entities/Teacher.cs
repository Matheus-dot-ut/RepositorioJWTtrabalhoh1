using System.ComponentModel.DataAnnotations;

namespace Uniaraxa.Domain.Entities;

public class Teacher
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail é obrigatório")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    public string Email { get; set; } = string.Empty;

    public string UrlLattes { get; set; } = string.Empty;

    public DateTime DataAdmissao { get; set; } = DateTime.Now;
}
