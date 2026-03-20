using GestaoEventos.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoEventos.Data;
public class ApplicationDbContext : IdentityDbContext
{
    public  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    // declarar model que acabou de criar
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Local> Locais { get; set; }
    public DbSet<Evento> Eventos { get; set; }

}

// Passo 3:
// Criar a migration que será responsável por
// fazer uma estrutura em SQL baseada nas Models
// Comandos: 
// 1. add-migration AddCategorias
// 2. Update-database

//onde vai para colocar os comandos aima: 
//Ferramentas -> Genrenciador de pacotes do nuget -> Console 
