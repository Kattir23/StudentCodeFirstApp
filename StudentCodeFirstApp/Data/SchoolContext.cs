using System.Data.Entity;

namespace StudentCodeFirstApp
{
    public class SchoolContext : DbContext
    {
        // Se define el nombre de la cadena de conexión o de la base de datos local que se creará
        public SchoolContext() : base("name=SchoolDBConnectionString")
        {
        }

        // Esta propiedad se convertirá en la tabla "Students" en la base de datos
        public DbSet<Student> Students { get; set; }
    }
}