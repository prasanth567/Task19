using Task19MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Task19MVC.DataContext
{
    public class ClientDataContext : DbContext
    {
        public ClientDataContext(DbContextOptions<ClientDataContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
    }



}
