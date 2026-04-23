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
    public partial class samplepos : Form
    {
        public samplepos(string order_type)
        {
            InitializeComponent();
            lblType.Text = order_type;
		}

        private void SimplePOS_Load(object sender, EventArgs e)
        {

        }
    }
}
