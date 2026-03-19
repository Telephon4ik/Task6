using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonBook_Click(object sender, EventArgs e)
        {
            Book book = new Book("Мастер и Маргарита", "Булгаков", 1967);
            labelBook.Text = book.DisplayInfo();
            labelTitle.Text = "Название: " + book.title;
            labelAuthor.Text = "Автор: " + book.author;
            labelYear.Text = "Год: " + book.year;
        }
    }
}
