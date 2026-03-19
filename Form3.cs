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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void buttonPoint_Click(object sender, EventArgs e)
        {
            Point p1 = new Point();
            p1.X = 2;
            p1.Y = 3;

            Point p2;
            p2.X = 5;
            p2.Y = 7;

            labelYX.Text = p1.PrintCoordinates();
            labelYX2.Text = p2.PrintCoordinates();

            p1.Move(5, -3);
     
            labelYXResult.Text = p1.PrintCoordinates();
        }
    }
}
