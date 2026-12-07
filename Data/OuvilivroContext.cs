using Microsoft.EntityFrameworkCore;

public class OuvilivroContext(DbContextOptions<OuvilivroContext> options) : DbContext(options)
{
    public DbSet<Ouvilivro.Models.Livro> Livro { get; set; } = default!;
    public DbSet<Ouvilivro.Models.Capitulo> Capitulo { get; set; } = default!;
}
