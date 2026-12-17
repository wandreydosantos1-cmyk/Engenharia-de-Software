using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models;

public class Produto
{
    [Range(1, int.MaxValue)]
    public int Codigo { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    public decimal Valor { get; set; }
}