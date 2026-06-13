using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Homework_4.Models
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Studio> Studios { get; set; } = new();
    }
}
