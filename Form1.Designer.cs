namespace Infolab
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnScan = new Button();
            tabControl1 = new TabControl();
            tabPage6 = new TabPage();
            rtbMB = new RichTextBox();
            tabPage1 = new TabPage();
            rtbCPU = new RichTextBox();
            tabPage2 = new TabPage();
            rtbGPU = new RichTextBox();
            tabPage3 = new TabPage();
            rtbRAM = new RichTextBox();
            tabPage4 = new TabPage();
            rtbDisk = new RichTextBox();
            tabPage5 = new TabPage();
            rtbOS = new RichTextBox();
            tabPage7 = new TabPage();
            rtbDisplay = new RichTextBox();
            btnAbout = new Button();
            tabControl1.SuspendLayout();
            tabPage6.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tabPage5.SuspendLayout();
            tabPage7.SuspendLayout();
            SuspendLayout();
            // 
            // btnScan
            // 
            btnScan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnScan.ForeColor = SystemColors.InactiveCaptionText;
            btnScan.Location = new Point(661, 411);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(107, 29);
            btnScan.TabIndex = 0;
            btnScan.Text = "Detect";
            btnScan.UseVisualStyleBackColor = true;
            btnScan.Click += button1_Click;
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage7);
            tabControl1.Font = new Font("Segoe UI", 9F);
            tabControl1.Location = new Point(28, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(736, 393);
            tabControl1.TabIndex = 1;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(rtbMB);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(728, 365);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Motherboard";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // rtbMB
            // 
            rtbMB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbMB.BackColor = SystemColors.InfoText;
            rtbMB.Font = new Font("Segoe UI", 16F);
            rtbMB.ForeColor = SystemColors.Window;
            rtbMB.Location = new Point(0, 3);
            rtbMB.Name = "rtbMB";
            rtbMB.ReadOnly = true;
            rtbMB.Size = new Size(736, 359);
            rtbMB.TabIndex = 0;
            rtbMB.Text = "";
            rtbMB.TextChanged += rtbMB_TextChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(rtbCPU);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(728, 365);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "CPU";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // rtbCPU
            // 
            rtbCPU.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbCPU.BackColor = SystemColors.ActiveCaptionText;
            rtbCPU.Font = new Font("Segoe UI", 16F);
            rtbCPU.ForeColor = SystemColors.Window;
            rtbCPU.Location = new Point(0, 3);
            rtbCPU.Name = "rtbCPU";
            rtbCPU.ReadOnly = true;
            rtbCPU.Size = new Size(736, 359);
            rtbCPU.TabIndex = 0;
            rtbCPU.Text = "";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(rtbGPU);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(728, 365);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "GPU";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // rtbGPU
            // 
            rtbGPU.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbGPU.BackColor = SystemColors.ActiveCaptionText;
            rtbGPU.Font = new Font("Segoe UI", 16F);
            rtbGPU.ForeColor = SystemColors.Window;
            rtbGPU.Location = new Point(0, 3);
            rtbGPU.Name = "rtbGPU";
            rtbGPU.ReadOnly = true;
            rtbGPU.Size = new Size(736, 359);
            rtbGPU.TabIndex = 0;
            rtbGPU.Text = "";
            rtbGPU.TextChanged += rtbGPU_TextChanged;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(rtbRAM);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(728, 365);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "RAM";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // rtbRAM
            // 
            rtbRAM.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbRAM.BackColor = SystemColors.ActiveCaptionText;
            rtbRAM.Font = new Font("Segoe UI", 16F);
            rtbRAM.ForeColor = SystemColors.Window;
            rtbRAM.Location = new Point(0, 3);
            rtbRAM.Name = "rtbRAM";
            rtbRAM.ReadOnly = true;
            rtbRAM.Size = new Size(736, 359);
            rtbRAM.TabIndex = 0;
            rtbRAM.Text = "";
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(rtbDisk);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(728, 365);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Disks";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // rtbDisk
            // 
            rtbDisk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbDisk.BackColor = SystemColors.ActiveCaptionText;
            rtbDisk.Font = new Font("Segoe UI", 16F);
            rtbDisk.ForeColor = SystemColors.Window;
            rtbDisk.Location = new Point(0, 3);
            rtbDisk.Name = "rtbDisk";
            rtbDisk.ReadOnly = true;
            rtbDisk.Size = new Size(736, 359);
            rtbDisk.TabIndex = 0;
            rtbDisk.Text = "";
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(rtbOS);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(728, 365);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "OS";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // rtbOS
            // 
            rtbOS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbOS.BackColor = SystemColors.ActiveCaptionText;
            rtbOS.Font = new Font("Segoe UI", 16F);
            rtbOS.ForeColor = SystemColors.MenuBar;
            rtbOS.Location = new Point(0, 3);
            rtbOS.Name = "rtbOS";
            rtbOS.ReadOnly = true;
            rtbOS.Size = new Size(736, 359);
            rtbOS.TabIndex = 0;
            rtbOS.Text = "";
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(rtbDisplay);
            tabPage7.Location = new Point(4, 24);
            tabPage7.Name = "tabPage7";
            tabPage7.Size = new Size(728, 365);
            tabPage7.TabIndex = 6;
            tabPage7.Text = "Display";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // rtbDisplay
            // 
            rtbDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbDisplay.BackColor = SystemColors.ActiveCaptionText;
            rtbDisplay.Font = new Font("Segoe UI", 16F);
            rtbDisplay.ForeColor = SystemColors.Window;
            rtbDisplay.Location = new Point(0, 3);
            rtbDisplay.Name = "rtbDisplay";
            rtbDisplay.ReadOnly = true;
            rtbDisplay.Size = new Size(736, 359);
            rtbDisplay.TabIndex = 0;
            rtbDisplay.Text = "";
            // 
            // btnAbout
            // 
            btnAbout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAbout.ForeColor = SystemColors.InactiveCaptionText;
            btnAbout.Location = new Point(548, 411);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(107, 29);
            btnAbout.TabIndex = 2;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAbout);
            Controls.Add(tabControl1);
            Controls.Add(btnScan);
            DoubleBuffered = true;
            ForeColor = SystemColors.Window;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(600, 450);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Infolab++";
            tabControl1.ResumeLayout(false);
            tabPage6.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tabPage5.ResumeLayout(false);
            tabPage7.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnScan;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage6;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private RichTextBox rtbMB;
        private TabPage tabPage7;
        private RichTextBox rtbCPU;
        private RichTextBox rtbGPU;
        private RichTextBox rtbRAM;
        private RichTextBox rtbDisk;
        private RichTextBox rtbOS;
        private RichTextBox rtbDisplay;
        private Button btnAbout;
    }
}
