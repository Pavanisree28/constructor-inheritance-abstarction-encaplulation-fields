using System;
using System.IO.Pipes;
using System.Xml.Linq;

namespace SchoolManagementSystem
{
    abstract class perosn
    {
        public string name;
        public int age;

        public perosn(string Name, int Age)
        {
            name = Name;
            age = Age;
        }
        public void display()
        {
            Console.WriteLine(" persong name is:" + name);
            Console.WriteLine("person age is:" + age);
        }
        public  abstract void role();
    }
    class student: perosn
    {

        int rollno;
        public student(string Name,int Age,int Rollno):base(Name,Age)
        {
            name = Name;
            age = Age;
            rollno = Rollno;
        }
        public void study()
        {
            Console.WriteLine("student are studying :");
        }
        public override void role()
        {
            Console.WriteLine("stduent name are:" + name);
            Console.WriteLine("stduent age is:" + age);
            Console.WriteLine("stdeunt rollno is :" + rollno);
        }
    }
    class teacher: perosn
    {
        string sub;
        public teacher(string Name ,int Age,int Rollno,string Subject):base(Name,Age)
        {
            name=Name;
           age=Age;
            sub = Subject;
        }
        public void subject ()
        {
            Console.WriteLine("Teacher is teaching the subject:"+sub);
        }
        public override void role()
        {
            Console.WriteLine("Teacher name are:" + name);
            Console.WriteLine("Teacher age is:" + age);
            Console.WriteLine("Teacher subject is :" + sub);
        }
    }




    internal class Program
    {
        static void Main(string[] args)
        {
            student s = new student("ram",23,12222);
            s.role();
            s.display();
            s.study();

            teacher ter = new teacher("sita", 32, 12333, "telugu");
            ter.display();
            ter.role();
            ter.subject();
        }
    }
}