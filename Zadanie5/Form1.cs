using System;
using System.Windows.Forms;

namespace Zadanie5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //-==============================ЗАДАЧА 1===================
        private void button1_Click(object sender, EventArgs e)
        {
            Book.BookShow(label2);
        }

        //+++++++++++++++++++++++ЗАДАЧА 2 ++++++++++++++++++++++=
        private void button2_Click(object sender, EventArgs e)
        {
            Student.CreateStudents(label3);
        }

        //+++++++++++++++++++++++ЗАДАЧА 3 ++++++++++++++++++++++=
        private void button3_Click(object sender, EventArgs e)
        {
            Car.CreateCars(label5);
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Triangle.CreateTriangles(label7);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Point.CreatePoints(label10);
        }
    }
}
