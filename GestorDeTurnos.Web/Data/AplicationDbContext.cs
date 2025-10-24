using GestorDeTurnos.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestorDeTurnos.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TiposDeTurno> TiposDeTurno { get; set; }
}