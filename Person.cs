using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace model
{
    public class Person:BaseEntity
    {
        private string firstName;
        private string lastName;
        private City cityCode;

        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public City CityCode { get => cityCode; set => cityCode = value; }

        public override string ToString()
        {
            return $"{ base.ToString()} { FirstName} { LastName}"
                 + $" { CityCode} ";
        }
    }
}
