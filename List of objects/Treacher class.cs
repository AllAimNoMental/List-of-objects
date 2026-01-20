using Students;
using System;
using System.Collections.Generic;
using System.Text;

namespace Teacher
{

    public class Professor
    {
        public string Name;
        public List<Student> Students;

        public Professor(string name)
        {
            this.Name = name;
            Students = new List<Student>();
        }
        public void AddStudent(Student student)
        {
            Students.Add(student);
        }
        public void displayName()
        {
            Console.WriteLine("Proffesor:" + Name);
            foreach (Student stu in Students)
            {
                Console.WriteLine(" Student Name: " + stu.Name + " /Grade:" + stu.Grade);
            }
        }


    }
}
