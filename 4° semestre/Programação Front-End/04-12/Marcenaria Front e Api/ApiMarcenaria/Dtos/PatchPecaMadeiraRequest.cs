using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMarcenaria.Dtos;

public class PatchPecaMadeiraRequest
{
    public Guid? TipoId { get; set; }
    public string? Nome { get; set; }
    public decimal? Altura { get; set; }
    public decimal? Comprimento { get; set; }
    public decimal? Espessura { get; set; }
}
