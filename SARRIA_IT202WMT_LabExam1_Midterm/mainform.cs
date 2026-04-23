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
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void pOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

       

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSinc();
        }

        private void POSinc()
        {
            POS_ex p = new POS_ex();
            p.MdiParent = this;
            p.Show();

        }

		private void POS_Ordering()
		{
			POS_ord p = new POS_ord();
			p.MdiParent = this;
			p.Show();

		}

		private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POS_Ordering();
		}

        private void samplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string message = "For Price Checking";
			samplepos p = new samplepos(message);
			p.MdiParent = this;
			p.Show();
		}

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POSinc();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POS_Ordering();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            user u = new user();
            u.MdiParent = this;
            u.Show();
		}

        private void windowToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileVertical);
		}

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.TileHorizontal);
		}

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
			this.LayoutMdi(MdiLayout.Cascade);
		}
    }
}