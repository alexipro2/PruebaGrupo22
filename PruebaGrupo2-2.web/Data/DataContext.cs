using Microsoft.EntityFrameworkCore;
using PruebaGrupo2_2.web.Models;

namespace PruebaGrupo2_2.web.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options):base
            (options)
        {
           
        }

        public DbSet<TareaEntity> Tareas { get; set; }

    }
}
