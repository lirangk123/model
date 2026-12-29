using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace model
{
    public class TeacherForStudent:BaseEntity
    {
        private Student stuData;
        private Teacher teaData;

        public Student StuData { get => stuData; set => stuData = value; }
        public Teacher TeaData { get => teaData; set => teaData = value; }

        public override string ToString()
        {
            return $"{base.ToString()} {StuData} {TeaData}";
        }
    }
}
