using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    public class StudentAverage
    {
        public int StudentID { get; set; }
        public string Name { get; set; }
        public string GradeLevel { get; set; }
        public string Section { get; set; }

        public double TotalSubjectGrades { get; set; }
        public int SubjectCount { get; set; }

        public double GeneralAverage
        {
            get
            {
                return SubjectCount > 0 ? TotalSubjectGrades / SubjectCount : 0;
            }
        }
    }
}

