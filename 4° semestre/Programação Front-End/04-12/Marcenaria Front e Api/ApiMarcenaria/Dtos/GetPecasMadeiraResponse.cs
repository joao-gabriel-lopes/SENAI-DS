namespace ApiMarcenaria.Dtos;

public record GetPecasMadeiraResponse
{
    public Guid? Id { get; set; }
    public string? Tipo { get; set; }
    public string? Nome { get; set; }
    public decimal? Altura { get; set; }
    public decimal? Comprimento { get; set; }
    public decimal? Espessura { get; set; }
}
