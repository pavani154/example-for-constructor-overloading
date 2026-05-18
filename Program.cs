using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace example_for_constructor_overloading
{
    class student
    {
        int sid;
        string sname;
        public student()
        {
            sid = 1;
            sname = "Abc";
        }
        public  student(int id)
        {
            sid = id;
            sname = "Not provided";
        }
        public student (int id, string Sname)
        {
            sid = id;
            sname = Sname;

        }
        public void DisplayStuent()
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("stduent name is :" + sname);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student student = new student();
            student.DisplayStuent();
            student s=new student(101,"ram");
            s.DisplayStuent();
            student std = new student(103);
            std.DisplayStuent();
       }
    }
}
