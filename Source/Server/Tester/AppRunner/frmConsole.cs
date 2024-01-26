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

            this.Text = app;

            this.ActiveControl = this.txtOutput;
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
                    this.txtOutput.AppendText(text);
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
