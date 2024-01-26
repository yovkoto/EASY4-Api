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

    public partial class frmMain : Form
    {
        Dictionary<string, Process> processes = new Dictionary<string, Process>();

        Dictionary<string, AppCtrl> controls = new Dictionary<string, AppCtrl>();

        System.Timers.Timer timer = null;

        public frmMain()
        {
            InitializeComponent();

            createButtons();

            //this.TopMost = true;

            this.timer = new System.Timers.Timer()
            {
                Interval = 500,
                Enabled = true,
            };

            this.timer.Elapsed += (o, e) => {
                foreach (var k in this.controls)
                {
                    var p = AppUtils.Find(k.Value.ProcessName);

                    if (p == null)
                    {
                        if (k.Value.State.HasFlag(EAppState.running))
                            k.Value.Switch(~EAppState.running);
                    }
                    else
                    {
                        if (!k.Value.State.HasFlag(EAppState.running))
                            k.Value.Switch(EAppState.running);
                    }
                }
            };
        }

        private void createButtons() {
            lvButtons.Controls.Clear();

            foreach (var k in ConfigurationManager.AppSettings.AllKeys)
            {
                if (!k.StartsWith("msapp")) continue;

                var c = new AppCtrl(this, new KeyValuePair<string, string>(k, ConfigurationManager.AppSettings[k])) { };

                this.controls.Add(k, c);

                lvButtons.Controls.Add(c);

                /*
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
                */
            }
        }

        public bool IsProcessOpen(string name)
        {
            //here we're going to get a list of all running processes on
            //the computer
            foreach (Process clsProcess in Process.GetProcesses())
            {
                //now we're going to see if any of the running processes
                //match the currently running processes. Be sure to not
                //add the .exe to the name you provide, i.e: NOTEPAD,
                //not NOTEPAD.EXE or false is always returned even if
                //notepad is running.
                //Remember, if you have the process running more than once, 
                //say IE open 4 times the loop thr way it is now will close all 4,
                //if you want it to just close the first one it finds
                //then add a return; after the Kill
                if (clsProcess.ProcessName.Contains(name))
                {
                    //if the process is found to be running then we
                    //return a true
                    return true;
                }
            }
            //otherwise we return a false
            return false;
        }
    }
}
