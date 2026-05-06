using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Student:Person
    {
		private int grade;

        static List<Student> Students=new List<Student>();

    
        public int Grade
		{
			get { return grade; }
			set { grade = value; }
		}
        public Student(int id, string name,int grade) : base(id, name)
        {
            this.Grade=grade;
            Students.Add(this);
        }

        public override string ToString()
        {
            return $"Id={this.Id} ,Name= {Name} ,Grade={Grade}";
        }
        
        public static void Display()
        {
            foreach (var student in Students)
            {
                Console.WriteLine(student.ToString());
            }
        }

    }
    }
