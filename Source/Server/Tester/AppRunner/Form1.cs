using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppRunner
{
    public partial class Form1 : Form
    {
        Dictionary<string, Process> processes = new Dictionary<string, Process>();

        public Form1()
        {
            InitializeComponent();

            createButtons();

            this.TopMost = true;
        }

        private void createButtons() {
            lvButtons.Controls.Clear();

            foreach (var k in ConfigurationManager.AppSettings.AllKeys)
            {
                if (!k.StartsWith("msapp")) continue;

                Button b = new Button()
                {
                    Text = "start "  + k.Replace("msapp:", ""),
                    Tag = k,
                    BackColor = Color.Green,
                    ForeColor= Color.White,
                    Visible = true,
                    Width = 200,
                    IsAccessible = true,
                    Margin = new Padding(5)
                };

                b.Click += (o, e) => {
                    if (o != null)
                    {
                        var current = o as Button;
                        var config = ConfigurationManager.AppSettings[current.Tag.ToString()];

                        if (current.Text.StartsWith("start"))
                        {
                            current.BackColor = Color.Blue;
                            current.Text = "stop " + current.Tag.ToString().Replace("msapp:", "");
                            Process process = new Process();
                            var sa = config.Split(';');


                            var exeFile = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.GetDirectoryName(sa[0])),
                                System.IO.Path.GetFileName(sa[0]));

                            process.StartInfo.FileName = exeFile;
                            process.StartInfo.Arguments = "-n"  + (sa.Length == 0 ? "" : " --environment=Development --urls=" + sa[1]);
                            process.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(sa[0]);
                            process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                            process.Start();

                            this.processes.Add(current.Tag.ToString(), process);
                        }
                        else
                        {
                            var process = this.processes.Where(x => x.Key == current.Tag.ToString()).FirstOrDefault();

                            if (process.Value != null)
                            {

                                current.Text = "start " + current.Tag.ToString().Replace("msapp:", "");
                                current.BackColor = Color.Green;
                                this.processes.Remove(process.Key);
                                try
                                {
                                    process.Value.Kill();
                                }
                                catch { }
                            }
                        }
                    }
                };
                lvButtons.Controls.Add(b);
            }
        }

        private void appWrapper1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
