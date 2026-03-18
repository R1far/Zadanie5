using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

//=======Задача 1=====
namespace Zadanie5
{
    public class Book
    {
        public string title = "Неизвестно";
        public int pages;

        public string GetInfo()
        {
            return $"Книга: {title}, страниц: {pages}";
        }

        public static void BookShow(Label label)
        {
            Book book1 = new Book();
            book1.title = "Война и мир";
            book1.pages = 1200;

            Book book2 = new Book();
            book2.title = "1984";
            book2.pages = 300;

            Book book3 = new Book();
            book3.pages = 500;

            string result = book1.GetInfo() + "\n";

            result += book2.GetInfo() + "\n";

            result += book3.GetInfo();

            label.Text = result;
        }
    }

}
