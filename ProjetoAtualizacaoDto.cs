using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class ProjetoAtualizacaoDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }

    [Required, RegularExpression("^(Pendente|Em andamento|Concluído|Cancelado)$",
        ErrorMessage = "Status deve ser Pendente, Em andamento, Concluído ou Cancelado.")]
    public string Status { get; set; } = "Pendente";
}
