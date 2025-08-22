using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDatabase.Models;

namespace WpfDatabase.Model
{
    public class Zoo
    {
        public string Id { get; set; }
        public string Location { get; set; }

        public Zoo() { }

        public Zoo(string location)
        {
            Id = Guid.NewGuid().ToString();
            Location = location;
        }

        public override string ToString()
        {
            return $"Zoo Id:{Id}, Location:{Location}";
        }

        public async Task RemoveAnimalAsync(ZooContext ctx, Animal animal)
        {
            List<ZooAnimal> toDel = ctx.ZooAnimals.Where(x => x.ZooId == Id && x.AnimalId == animal.Id)
                .ToList();
            ctx.ZooAnimals.RemoveRange(toDel);
            await ctx.SaveChangesAsync();
        }

        public async Task AddAnimalAsync(ZooContext ctx, Animal animal)
        {
            ZooAnimal za = new ZooAnimal(Id, animal.Id);
            ctx.ZooAnimals.Add(za);
            await ctx.SaveChangesAsync();
        }

        public List<Animal> GetAnimals(ZooContext ctx)
        {
            List<Animal> l = ctx.ZooAnimals.Where(x => Id == x.ZooId)
                    .Join(
                        ctx.Animals,
                        (i) => i.AnimalId,
                        (i) => i.Id,
                        (prev, animal) => animal
                    ).ToList();
            return l;
        }
    }
}
