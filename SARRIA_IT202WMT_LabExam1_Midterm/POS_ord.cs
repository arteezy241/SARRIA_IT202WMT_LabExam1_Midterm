using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SARRIA_IT202WMT_LabExam1_Midterm
{
    public partial class POS_ord : Form
    {
        public POS_ord()
        {
            InitializeComponent();
        }

        private void POSOrdering_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string order_type = "DINE IN";
            samplepos s = new samplepos(order_type);
            s.Show();
		}

        private void button3_Click(object sender, EventArgs e)
        {
			string order_type = "TAKE-OUT";
			samplepos s = new samplepos(order_type);
			s.Show();
		}
    }
}
