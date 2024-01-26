namespace AppRunner
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Diagnostics;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    public enum EAppState
    {
        undfined = 0, running = 1, min = 2, max = 3
    }


    public partial class AppCtrl : UserControl
    {
        KeyValuePair<string, string> config;

        public EAppState State { get; private set; }

        public AppCtrl(KeyValuePair<string, string> config)
        {
            InitializeComponent();

            this.HandleCreated += (oh, eh) => {
                this.config = config;

                this.btnLaunch.Text = config.Key.Replace("msapp:", "");

                this.btnLaunch.Click += (o, e) => {
                    var current = o as Button;

                    if (!this.State.HasFlag(EAppState.running))
                    {
                        this.Launch();
                    }
                    else
                    {
                        var process = AppUtils.Find(this.ProcessName);

                        if (process != null)
                        {
                            try
                            {
                                process.Kill();

                                this.Switch(~EAppState.running);
                            }
                            catch { }
                        }
                    }
                };

                this.btnFind.Click += (o, e) => {
                    var p = AppUtils.Find(this.ProcessName);

                    if (p != null)
                    {
                        AppUtils.Focus(p);
                    }
                };

                this.ReDraw();
            };
        }

        public string MicroserviceDir
        {
            get
            {
                return this.config.Value.Split(';')[0];
            }
        }

        public string ProcessName
        {
            get
            {
                return this.config.Value.Substring(this.config.Value.LastIndexOf("\\") + 1).Split(';')[0];
            }
        }

        public string MicroserviceUrl
        {
            get
            {
                return this.config.Value.Substring(this.config.Value.LastIndexOf("\\") + 1).Split(';')[1];
            }
        }

        public void Switch(EAppState state)
        {
            System.Diagnostics.Trace.WriteLine($"Change state {this.State} with {state}");

            if((int)state > 0)
                this.State |= state;
            else
                this.State &= state;

            this.ReDraw();
        }

        void Launch()
        {
            try
            {
                Process process = new Process();

                var exeFile = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.GetDirectoryName(this.MicroserviceDir)),
                    System.IO.Path.GetFileName(this.MicroserviceDir));

                process.StartInfo.FileName = exeFile;
                process.StartInfo.Arguments = "-n --environment=Development --urls=" + this.MicroserviceUrl;
                process.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(this.MicroserviceDir);
                process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                process.Start();

                this.Switch(EAppState.running);
            }
            finally { }
        }

        void ReDraw()
        {
            if (this.IsHandleCreated)
            {
                Invoke(new Action(() =>
                {
                    if (this.State.HasFlag(EAppState.running))
                    {
                        this.BackColor = Color.DodgerBlue;

                        this.btnFind.Enabled = this.btnMin.Enabled = true;
                    }
                    else
                    {
                        this.BackColor = Color.Salmon;

                        this.btnFind.Enabled = this.btnMin.Enabled = false;
                    }
                }));
            }

            if (this.IsHandleCreated)
            {
                Invoke(new Action(() =>
                {
                    this.Refresh();
                }));
            }
        }
    }
}
