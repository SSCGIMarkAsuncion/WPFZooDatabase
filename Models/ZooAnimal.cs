using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDatabase.Model;

namespace WpfDatabase.Models
{
    public class ZooAnimal
    {
        public string Id { get; set; }
        public string ZooId { get; set; }
        public string AnimalId { get; set; }
        public virtual Zoo Zoo { get; set; }
        public virtual Animal Animal { get; set; }

        public ZooAnimal() { }
        public ZooAnimal(string zooId, string animalId)
        {
            Id = Guid.NewGuid().ToString();
            ZooId = zooId;
            AnimalId = animalId;
        }
    }
}
