namespace SistemaWebCRUD.Models;

public class Produto
{
    public int Codigo { get; set; }
    
    public string Nome { get; set; } = string.Empty;
    
    public double Preco { get; set; }

    public int Quantidade { get; set; }
    public double ValorTotal { get; set; }
}