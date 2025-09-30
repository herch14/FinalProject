using Microsoft.EntityFrameworkCore;

namespace MediCore_SuperFinal.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


    }
}
