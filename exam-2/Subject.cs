using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_2
{
    internal class Subject : ICloneable , IComparable<Subject>
    {
        public int SubjectId {  get; set; }
        public string SubjectName { get; set; }
        public Exam SubjectExam { get; set; }
        public Subject (int subjectId , string subjectName , Exam subjectExam)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
            SubjectExam = subjectExam;
        }
        public void CreateExam (Exam exam)
        {
            SubjectExam = exam;
        }
        public override string ToString()
        {
            return $"{SubjectName} {SubjectId}";
        }

        public object Clone()
        {
            return new Subject (SubjectId , SubjectName,SubjectExam);
        }

        public int CompareTo(Subject other)
        {
            return SubjectId.CompareTo(other.SubjectId);
        }
    }
}
