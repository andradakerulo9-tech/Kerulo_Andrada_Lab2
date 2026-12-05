using Microsoft.EntityFrameworkCore;

public class Kerulo_Andrada_Lab2Context(DbContextOptions<Kerulo_Andrada_Lab2Context> options) : DbContext(options)
{
    public DbSet<Kerulo_Andrada_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Kerulo_Andrada_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Kerulo_Andrada_Lab2.Models.Author> Author { get; set; } = default!;
}
