using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Homework_4.Models
{
    public class Game
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Style { get; set; }

        public bool IsMultiplayer { get; set; }

        public int SoldCopies { get; set; }

        public int StudioId { get; set; }

        public Studio Studio { get; set; }
    }
}
