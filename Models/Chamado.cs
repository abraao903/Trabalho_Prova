namespace API.Models;



public class Chamado
{
    public int? Id { get; set; }
    public string? Descricao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public string? Status { get; set; } = "Aberto";
}
