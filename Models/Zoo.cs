using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDatabase.Model
{
    public class Zoo
    {
        public string Id { get; set; }
        public string Location { get; set; }

        public override string ToString()
        {
            return $"Zoo Id:{Id}, Location:{Location}";
        }
    }
}
