namespace ApiMarcenaria.Models;

public class TipoMadeira
{
    public TipoMadeira()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }
    public string? Nome { get; set; }
    public decimal? PrecoVolume { get; set; }
    public string? Descricao { get; set; }
}
