using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject
{
    internal class CurrentUser
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; }
        public static string AdvisoryGrade { get; set; }
        public static string AdvisorySection { get; set; }
        public static string Role { get; set; }
        public static bool IsTeacher => Role == "Teacher";
        public static bool IsPrincipal => Role == "Principal";

        public static int? ActiveAccessID { get; set; }
        public static string ActiveGradeLevel { get; set; }
        public static string ActiveSection { get; set; }
        public static int? ActiveSubjectID { get; set; }
        public static string ActiveSubjectName { get; set; }

        public static void Logout()
        {
            UserID = 0;
            FullName = null;
            Role = null;
            AdvisoryGrade = null;
            AdvisorySection = null;

            ActiveAccessID = null;
            ActiveGradeLevel = null;
            ActiveSection = null;
            ActiveSubjectID = null;
            ActiveSubjectName = null;
        }

      
        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }  
            public string GradeLevel { get; set; }  
            public string Section { get; set; } 

            public ComboBoxItem(string text, int value,
                                string gradeLevel, string section)
            {
                Text = text;
                Value = value;
                GradeLevel = gradeLevel;
                Section = section;
            }

            public override string ToString() => Text;
        }
    }
}
