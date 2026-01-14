using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MDIForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        FormA formA = null;
        FormB formB = null;
        FormC formC = null;
        private void MnuFormA_Click(object sender, EventArgs e)
        {
            if (formA == null || formA.IsDisposed)
            {
                formA = new FormA();
                formA.MdiParent = this;
                formA.Show();

            }
            else
            {
                formA.BringToFront();
            }



        }

        private void MnuFormB_Click(object sender, EventArgs e)
        {
            if (formB == null || formB.IsDisposed)
            {
                formB = new FormB();
                formB.MdiParent = this;
                formB.Show();
            }
            else
            {
                formB.BringToFront();
            }
        }

        private void ฟอรมCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (formC == null || formC.IsDisposed)
            {
                formC = new FormC();
                formC.MdiParent = this;
                formC.Show();
            }
            else
            {
                formC.BringToFront();
            }
        }

        private void MnuFormMax_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void ยอToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void MnuFormNormal_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void MnuFormCloseProgram_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MnuClose_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                // สั่งปิดตัวที่อยู่หน้าสุด (Active)
                this.ActiveMdiChild.Close();
            }
            else
            {
                MessageBox.Show("ไม่มีฟอร์มลูกเปิดอยู่ครับ");
            }
        }

        private void MnuFormCloseAll_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                foreach (Form child in this.MdiChildren)
                {
                    child.Close();
                }
            }
            else
            {
                MessageBox.Show("ไม่มีฟอร์มลูกเปิดอยู่ครับ");
            }
        }
    }
}
