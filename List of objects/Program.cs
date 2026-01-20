
using Students;
using System.ComponentModel;
using Teacher;
public class Program
{

    static void Main()
    {
        Student student1 = new Student("Luis", 90);
        Student student2 = new Student("Josh", 40);
        Student student3 = new Student("Max", 75);

        Professor professor = new Professor("Mark");

        professor.AddStudent(student1);
        professor.AddStudent(student2);
        professor.AddStudent(student3);

        professor.displayName();



    }


}