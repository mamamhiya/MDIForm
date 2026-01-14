namespace MDIForm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            MnuFrom = new ToolStripMenuItem();
            MnuFormMax = new ToolStripMenuItem();
            MnuFormMin = new ToolStripMenuItem();
            MnuFormNormal = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            MnuClose = new ToolStripMenuItem();
            MnuFormCloseAll = new ToolStripMenuItem();
            MnuFormCloseProgram = new ToolStripMenuItem();
            MnuFormA = new ToolStripMenuItem();
            MnuFormB = new ToolStripMenuItem();
            ฟอรมCToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { MnuFrom, MnuFormA, MnuFormB, ฟอรมCToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1040, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // MnuFrom
            // 
            MnuFrom.DropDownItems.AddRange(new ToolStripItem[] { MnuFormMax, MnuFormMin, MnuFormNormal, toolStripMenuItem1, MnuClose, MnuFormCloseAll, toolStripMenuItem2, MnuFormCloseProgram });
            MnuFrom.Name = "MnuFrom";
            MnuFrom.Size = new Size(55, 24);
            MnuFrom.Text = "ฟอร์ม";
            // 
            // MnuFormMax
            // 
            MnuFormMax.Name = "MnuFormMax";
            MnuFormMax.Size = new Size(183, 26);
            MnuFormMax.Text = "ขยาย";
            MnuFormMax.Click += MnuFormMax_Click;
            // 
            // MnuFormMin
            // 
            MnuFormMin.Name = "MnuFormMin";
            MnuFormMin.Size = new Size(183, 26);
            MnuFormMin.Text = "ย่อ";
            MnuFormMin.Click += ยอToolStripMenuItem_Click;
            // 
            // MnuFormNormal
            // 
            MnuFormNormal.Name = "MnuFormNormal";
            MnuFormNormal.Size = new Size(183, 26);
            MnuFormNormal.Text = "ปกติ";
            MnuFormNormal.Click += MnuFormNormal_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(180, 6);
            // 
            // MnuClose
            // 
            MnuClose.Name = "MnuClose";
            MnuClose.Size = new Size(183, 26);
            MnuClose.Text = "ปิดฟอร์ม";
            MnuClose.Click += MnuClose_Click;
            // 
            // MnuFormCloseAll
            // 
            MnuFormCloseAll.Name = "MnuFormCloseAll";
            MnuFormCloseAll.Size = new Size(224, 26);
            MnuFormCloseAll.Text = "ปิดฟอร์มทั้งหมด";
            MnuFormCloseAll.Click += MnuFormCloseAll_Click;
            // 
            // MnuFormCloseProgram
            // 
            MnuFormCloseProgram.Name = "MnuFormCloseProgram";
            MnuFormCloseProgram.Size = new Size(183, 26);
            MnuFormCloseProgram.Text = "ปิดโปรแกรม";
            MnuFormCloseProgram.Click += MnuFormCloseProgram_Click;
            // 
            // MnuFormA
            // 
            MnuFormA.Name = "MnuFormA";
            MnuFormA.Size = new Size(91, 24);
            MnuFormA.Text = "เปิดฟอร์ม A";
            MnuFormA.Click += MnuFormA_Click;
            // 
            // MnuFormB
            // 
            MnuFormB.Name = "MnuFormB";
            MnuFormB.Size = new Size(90, 24);
            MnuFormB.Text = "เปิดฟอร์ม B";
            MnuFormB.Click += MnuFormB_Click;
            // 
            // ฟอรมCToolStripMenuItem
            // 
            ฟอรมCToolStripMenuItem.Name = "ฟอรมCToolStripMenuItem";
            ฟอรมCToolStripMenuItem.Size = new Size(90, 24);
            ฟอรมCToolStripMenuItem.Text = "เปิดฟอร์ม C";
            ฟอรมCToolStripMenuItem.Click += ฟอรมCToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(180, 6);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 532);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "MDI Form";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem MnuFrom;
        private ToolStripMenuItem MnuFormMin;
        private ToolStripMenuItem MnuFormA;
        private ToolStripMenuItem MnuFormB;
        private ToolStripMenuItem ฟอรมCToolStripMenuItem;
        private ToolStripMenuItem MnuFormMax;
        private ToolStripMenuItem MnuFormNormal;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem MnuFormCloseProgram;
        private ToolStripMenuItem MnuClose;
        private ToolStripMenuItem MnuFormCloseAll;
        private ToolStripSeparator toolStripMenuItem2;
    }
}