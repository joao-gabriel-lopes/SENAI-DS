namespace ApiMarcenaria.Models;

public class PecaMadeira
{
    public PecaMadeira()
    {
        Id = Guid.NewGuid();
    }
    public Guid Id { get; set; }
    public string? Nome { get; set; }
    public decimal? Altura { get; set; }
    public decimal? Comprimento { get; set; }
    public decimal? Espessura { get; set; }
    public Guid TipoMadeiraId { get; set; }
}
