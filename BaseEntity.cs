using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace model
{
    public class BaseEntity
    {
        private int id;
        public int Id { get => id; set => id = value; }

        public override string ToString()
        {
            return " "+ Id.ToString();
        }
    }
}
