using asp_api.Model.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace asp_api.Data
{
    public class applicationDbContext : DbContext
    {
        public applicationDbContext(

                  DbContextOptions<applicationDbContext> options)
                  : base(options) { }

        

    public DbSet<Student> Students { get; set; }

    }

}