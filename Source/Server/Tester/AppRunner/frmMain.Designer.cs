namespace AppRunner
{
    using System.Windows.Forms;

    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnArrangeCells = new System.Windows.Forms.Button();
            this.btnArrangeRows = new System.Windows.Forms.Button();
            this.btnHide = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnArrangeFloat = new System.Windows.Forms.Button();
            this.txtRoles = new System.Windows.Forms.TextBox();
            this.txtSys = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableMain.SuspendLayout();
            this.flowLayoutPanel.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1193, 643);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabPage1.Controls.Add(this.tableMain);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1185, 610);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableMain
            // 
            this.tableMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableMain.ColumnCount = 2;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableMain.Controls.Add(this.flowLayoutPanel, 1, 0);
            this.tableMain.Location = new System.Drawing.Point(6, 6);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 1;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1173, 598);
            this.tableMain.TabIndex = 3;
            // 
            // flowLayoutPanel
            // 
            this.flowLayoutPanel.Controls.Add(this.btnArrangeCells);
            this.flowLayoutPanel.Controls.Add(this.btnArrangeRows);
            this.flowLayoutPanel.Controls.Add(this.btnHide);
            this.flowLayoutPanel.Controls.Add(this.btnClose);
            this.flowLayoutPanel.Location = new System.Drawing.Point(882, 3);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(288, 592);
            this.flowLayoutPanel.TabIndex = 2;
            // 
            // btnArrangeCells
            // 
            this.btnArrangeCells.Image = ((System.Drawing.Image)(resources.GetObject("btnArrangeCells.Image")));
            this.btnArrangeCells.Location = new System.Drawing.Point(10, 10);
            this.btnArrangeCells.Margin = new System.Windows.Forms.Padding(10);
            this.btnArrangeCells.Name = "btnArrangeCells";
            this.btnArrangeCells.Size = new System.Drawing.Size(105, 97);
            this.btnArrangeCells.TabIndex = 6;
            this.btnArrangeCells.UseVisualStyleBackColor = true;
            this.btnArrangeCells.Click += new System.EventHandler(this.btnArrangeCells_Click);
            // 
            // btnArrangeRows
            // 
            this.btnArrangeRows.Image = ((System.Drawing.Image)(resources.GetObject("btnArrangeRows.Image")));
            this.btnArrangeRows.Location = new System.Drawing.Point(135, 10);
            this.btnArrangeRows.Margin = new System.Windows.Forms.Padding(10);
            this.btnArrangeRows.Name = "btnArrangeRows";
            this.btnArrangeRows.Size = new System.Drawing.Size(105, 97);
            this.btnArrangeRows.TabIndex = 9;
            this.btnArrangeRows.UseVisualStyleBackColor = true;
            this.btnArrangeRows.Click += new System.EventHandler(this.btnArrangeRows_Click);
            // 
            // btnHide
            // 
            this.btnHide.Image = ((System.Drawing.Image)(resources.GetObject("btnHide.Image")));
            this.btnHide.Location = new System.Drawing.Point(10, 127);
            this.btnHide.Margin = new System.Windows.Forms.Padding(10);
            this.btnHide.Name = "btnHide";
            this.btnHide.Size = new System.Drawing.Size(105, 97);
            this.btnHide.TabIndex = 7;
            this.btnHide.UseVisualStyleBackColor = true;
            this.btnHide.Click += new System.EventHandler(this.btnHide_Click);
            // 
            // btnClose
            // 
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.Location = new System.Drawing.Point(135, 127);
            this.btnClose.Margin = new System.Windows.Forms.Padding(10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(105, 97);
            this.btnClose.TabIndex = 8;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnArrangeFloat);
            this.tabPage2.Controls.Add(this.txtRoles);
            this.tabPage2.Controls.Add(this.txtSys);
            this.tabPage2.Controls.Add(this.textBox1);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1185, 610);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnArrangeFloat
            // 
            this.btnArrangeFloat.Image = ((System.Drawing.Image)(resources.GetObject("btnArrangeFloat.Image")));
            this.btnArrangeFloat.Location = new System.Drawing.Point(540, 370);
            this.btnArrangeFloat.Margin = new System.Windows.Forms.Padding(10);
            this.btnArrangeFloat.Name = "btnArrangeFloat";
            this.btnArrangeFloat.Size = new System.Drawing.Size(105, 97);
            this.btnArrangeFloat.TabIndex = 5;
            this.btnArrangeFloat.UseVisualStyleBackColor = true;
            // 
            // txtRoles
            // 
            this.txtRoles.Location = new System.Drawing.Point(182, 67);
            this.txtRoles.Name = "txtRoles";
            this.txtRoles.Size = new System.Drawing.Size(565, 26);
            this.txtRoles.TabIndex = 3;
            this.txtRoles.Text = "PortalAdministrator;E3_User";
            // 
            // txtSys
            // 
            this.txtSys.Location = new System.Drawing.Point(182, 23);
            this.txtSys.Name = "txtSys";
            this.txtSys.Size = new System.Drawing.Size(565, 26);
            this.txtSys.TabIndex = 2;
            this.txtSys.Text = "sys";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 137);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(727, 313);
            this.textBox1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1217, 667);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMain";
            this.Text = "Easy4 App Run";
            this.TopMost = true;
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableMain.ResumeLayout(false);
            this.flowLayoutPanel.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TextBox txtRoles;
        private System.Windows.Forms.TextBox txtSys;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private TableLayoutPanel tableMain;
        private FlowLayoutPanel flowLayoutPanel;
        private Button btnArrangeFloat;
        private Button btnArrangeCells;
        private Button btnHide;
        private Button btnClose;
        private Button btnArrangeRows;
    }
}

