using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo3.Models
{
    public class product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get;  set; }
        public Category Category { get; set; }
    }
}
