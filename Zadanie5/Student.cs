using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zadanie5
{
    public class Student
    {
        public string name;
        public int age;

        public Student() : this("Иван", 18)
        {
        }

        public Student(string name) : this(name, 18)
        {
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string PrintInfo()
        {
            return $"Имя: {name}, Возраст: {age}";
        }

        public static void CreateStudents(Label label)
        {
            Student student1 = new Student();
            Student student2 = new Student("Александр");
            Student student3 = new Student("Мария", 20);

            label.Text += student1.PrintInfo() + "\n";
            label.Text += student2.PrintInfo() + "\n";
            label.Text += student3.PrintInfo();
        }
    }
}
