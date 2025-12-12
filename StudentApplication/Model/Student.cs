using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApplication.Model
{
   public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Marks { get; set; }

        public override string ToString()
        {
            return $"Student [{Id}], {Name},{Marks}";
        }


    }
}
