using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace model
{
    public class City:BaseEntity
    {
        private string cityName;

        public string CityName { get => cityName; set => cityName = value; }

        public override string ToString()
        {
            return base.ToString() + " " + CityName.ToString();
        }
    }
}
