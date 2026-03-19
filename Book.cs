using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    class Book
    {
        public string title = "Неизвестно";
        public string author;
        public int year;
        public Book(string title, string author, int year)
        {
            this.title = title;
            this.author = author;
            this.year = year;
        }

        public string DisplayInfo()
        {
            return $"Название: {title}, Автор: {author}, Год: {year}";
        }
    }   
}
