using Microsoft.EntityFrameworkCore;

public class ApiMarcenariaContext(DbContextOptions<ApiMarcenariaContext> options) : DbContext(options)
{
    public DbSet<ApiMarcenaria.Models.TipoMadeira> TipoMadeira { get; set; } = default!;
}
