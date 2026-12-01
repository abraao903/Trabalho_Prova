using Microsoft.EntityFrameworkCore;
using API.Models;

namespace API.Data;

public class AppDataContext : DbContext
{
    public DbSet<Chamado> Chamados => Set<Chamado>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite("Data Source=DataBase.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Chamado>().HasData([
            new() { Id = 1, Descricao = "Formatar computador", CriadoEm = new(2026, 12, 7), Status = "Aberto" },
            new() { Id = 2, Descricao = "Trocar impressora", CriadoEm = new(2026, 12, 3), Status = "Aberto" },
            new() { Id = 3, Descricao = "Trocar teclado", CriadoEm = new(2026, 12, 14), Status = "Aberto" }
        ]);
}
