namespace ApiMarcenaria.Dtos;

public record GetPecasMadeiraIdResponse
{
    public Guid? Id { get; set; }
    public Guid? TipoId { get; set; }
    public string? Nome { get; set; }
    public decimal? Altura { get; set; }
    public decimal? Comprimento { get; set; }
    public decimal? Espessura { get; set; }
}
