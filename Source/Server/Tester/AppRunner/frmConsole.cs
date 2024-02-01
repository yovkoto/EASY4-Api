namespace AppRunner
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    public partial class frmConsole : Form
    {
        public frmConsole(string app)
        {
            InitializeComponent();

            this.Location = frmMain.Screen.WorkingArea.Location;

            this.Text = app;
            //this.FormClosing += (o, e) =>
            //{
            //    System.Diagnostics.Trace.WriteLine("close");
            //};
        }

        public void Append(string text)
        {
            try
            {
                this.Invoke(new MethodInvoker(delegate ()
                {
                    var c = Color.PaleTurquoise;

                    if (text.ToLower().IndexOf("exception") > 0)
                        c = Color.OrangeRed;
                    else if (text.Contains(" INF"))
                        c = Color.PaleTurquoise;
                    else if (text.Contains("DEBUG"))
                        c = Color.Violet;

                    this.box.AppendText("\r\n\r\n" + text, c);
                    //this.txtOutput.Text = this.txtOutput.Text + "\r\n" + text;

                    this.Refresh();
                }));
            }
            finally { }

            //this.Invoke<frmConsole>(() =>
            //{
            //    this.txtOutput.Text = this.txtOutput.Text + "\r\n\r\n" + text;
            //    this.Refresh();
            //});
            //if (this.IsHandleCreated)
            //{
            //    if (InvokeRequired)
            //    {
            //        this.BeginInvoke(new Action<string>(Append), new object[] { text });

            //        return;
            //    }

            //    this.txtOutput.Text = text + "\r\n\n" + this.txtOutput.Text;
            //}
        }
    }
}
