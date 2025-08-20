using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDatabase.Model;

namespace WpfDatabase.Models
{
    public class ZooContext : DbContext
    {
        public DbSet<Zoo> Zoos { get; set; }
        public DbSet<Animal> Animals { get; set; }
        public DbSet<ZooAnimal> ZooAnimals { get; set; }
        public ZooContext() : base(@"Server=localhost\SQLEXPRESS;Database=Zoo;Trusted_Connection=True;") { }
    }
}
