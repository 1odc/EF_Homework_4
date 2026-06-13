using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Homework_4.Models
{
    public class Studio
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string City { get; set; }

        public int CountryId { get; set; }

        public Country Country { get; set; }

        public List<Game> Games { get; set; } = new();
    }
}
