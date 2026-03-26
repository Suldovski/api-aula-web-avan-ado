using System.ComponentModel.DataAnnotations;

namespace ProdutosApi;

public class Produto{
    public int Id {get; set;}
    
    [Required(ErrorMessage = "O nome é obrigatório")]
    [MaxLength(120, ErrorMessage = "O nome não pode ter mais de 120 caracteres")]
    public string Nome {get; set;} = string.Empty;
    
    [Range(typeof(decimal),"0", "99999999999,99", ErrorMessage = "O Preço não pode ser negativo")]
    public decimal Preco {get; set;}

}