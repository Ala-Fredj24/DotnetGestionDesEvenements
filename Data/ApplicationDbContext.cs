using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionDesEvenements.Models;

namespace GestionDesEvenements.Data
{  
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Evenement> Events { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
    }
}
