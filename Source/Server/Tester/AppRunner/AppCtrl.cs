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
        public const int OffsetForm = 10;

        KeyValuePair<string, string> config;

        frmConsole console;

        Form parent;

        int index;

        public EAppState State { get; private set; }

        public AppCtrl(Form parent, KeyValuePair<string, string> config, int index)
        {
            InitializeComponent();

            this.parent = parent;

            this.index = index;

            this.HandleCreated += (oh, eh) => {
                this.config = config;

                this.btnLaunch.Text = config.Key.Replace("msapp:", "");

                //this.btnFind.Click += (o, e) => {
                //    var p = AppUtils.Find(this.ProcessName);

                //    if (p != null)
                //    {
                //        AppUtils.Focus(p);
                //    }
                //};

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
            this.Start();

            this.Switch(EAppState.running);
        }

        public void Start()
        {
            try
            {
                this.console = new frmConsole(this.ProcessName);
                this.console.Show();
                this.console.Left = this.index * AppCtrl.OffsetForm ;
                this.console.Top = this.index * AppCtrl.OffsetForm;

                this.console.FormClosed += (o, e) =>
                {
                    this.console = null;

                    this.btnLaunch_Click(null, null);
                };

                System.Threading.Thread.Sleep(1000);

                Process process = new Process();

                var exeFile = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.GetDirectoryName(this.MicroserviceDir)),
                    System.IO.Path.GetFileName(this.MicroserviceDir));

                process.StartInfo.FileName = exeFile;
                process.StartInfo.Arguments = "-n --environment=Development --urls=" + this.MicroserviceUrl;
                process.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(this.MicroserviceDir);
                process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.CreateNoWindow = true;

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        try
                        {
                            if (this.console != null)
                            {
                                this.BeginInvoke(new Action<string>(this.console.Append), new object[] { $"{e.Data}" });
                            }

                            //this.BeginInvoke(() => {
                            //    this.console.Append($"Output: {e.Data}");
                            //    //this.console.Invoke<frmConsole>(() => this.console.Append($"Output: {e.Data}"));
                            //});
                            //System.Diagnostics.Trace.WriteLine($"Output: {e.Data}");
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Trace.WriteLine(ex);
                        }
                    }
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        this.console.Append($"{e.Data}");
                    }
                };

                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                //process.WaitForExit();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex);
            }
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

        public void SetConsoleState(FormWindowState state)
        {
            if (this.console == null) return;

            this.console.WindowState = state;
        }

        public void ShowConsole()
        {
            this.SetConsoleState(FormWindowState.Normal);

            this.console.BringToFront();
        }

        public void SetConsolePosition(Screen screen, System.Drawing.Rectangle rect)
        {
            if (this.console == null) return;

            System.Diagnostics.Trace.WriteLine($"Repos {this.config.Key} {rect.Left}, {rect.Top}, {rect.Width}, {rect.Height}");

            this.console.Location = screen.WorkingArea.Location;
            this.console.Left = rect.Left;
            this.console.Top = rect.Top;
            this.console.Size = new System.Drawing.Size(rect.Width, rect.Height);
            this.Refresh();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            this.SetConsoleState(FormWindowState.Normal);

            this.console.BringToFront();
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            this.SetConsoleState(FormWindowState.Minimized);
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            this.SetConsoleState(FormWindowState.Normal);
        }

        public void Close()
        {
            this.btnLaunch_Click(null, null);
        }


        private void btnLaunch_Click(object sender, EventArgs e)
        {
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

                        if(this.console != null)
                            this.console.Close();

                        this.Switch(~EAppState.running);
                    }
                    catch { }
                }
            }
        }
    }
}
