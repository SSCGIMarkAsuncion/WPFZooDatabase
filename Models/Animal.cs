using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDatabase.Model;

namespace WpfDatabase.Models
{
    public class Animal
    {
        public string Id { get; set; }
        public string Name { get; set; }

        // parameterless constructor is required for EntityFramework for sql operations
        public Animal() { }
        public Animal(string name)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
        }

        public override string ToString()
        {
            return $"Animal Id:{Id}, Name:{Name}";
        }
    }
}
