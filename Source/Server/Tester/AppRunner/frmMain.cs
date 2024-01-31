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
        public static int Offset = 10;
        public static int Height = 200;

        Dictionary<string, Process> processes = new Dictionary<string, Process>();

        Dictionary<string, AppCtrl> controls = new Dictionary<string, AppCtrl>();

        System.Timers.Timer timer = null;

        System.Windows.Forms.FlowLayoutPanel lvButtons;

        int previous = -1;
        static int current = -1;

        public frmMain()
        {
            InitializeComponent();

            CreateComponents();

            createButtons();

            //AppUtils.SetDpiAwareness();

            this.Move += (o, e) =>
            {
                bool changed = CheckScreenChanged();

                if (changed == true)
                {
                    ScreenChanged();
                }
            };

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

        private bool CheckScreenChanged()
        {
            bool changed = false;
            current = GetScreenIndex();

            if (current != -1 && previous != -1 && current != previous) // form changed screen.
            {
                changed = true;
            }

            previous = current;

            return changed;
        }

        private int GetScreenIndex()
        {
            return Array.IndexOf(Screen.AllScreens, Screen.FromControl(this));
        }

        private void ScreenChanged()
        {
            System.Diagnostics.Trace.WriteLine("Screen " + current.ToString());
        }

        private void createButtons() {
            lvButtons.Controls.Clear();

            int i = 0;

            foreach (var k in ConfigurationManager.AppSettings.AllKeys)
            {
                if (!k.StartsWith("msapp")) continue;

                var c = new AppCtrl(this, new KeyValuePair<string, string>(k, ConfigurationManager.AppSettings[k]), i) { };

                this.controls.Add(k, c);

                lvButtons.Controls.Add(c);

                i++;
            }
        }

        void CreateComponents()
        {
            this.lvButtons = new System.Windows.Forms.FlowLayoutPanel();

            this.lvButtons.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvButtons.Location = new System.Drawing.Point(frmMain.Offset, frmMain.Offset);
            this.lvButtons.Name = "lvButtons";
            this.lvButtons.Size = new Size(100, 100);
            this.lvButtons.TabIndex = 1;

            // 
            // splitContainer.Panel1
            // 
            this.tableMain.Controls.Add(this.lvButtons, 0, 0);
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

        private void btnHide_Click(object sender, EventArgs e)
        {
            foreach (var c in this.controls)
            {
                if (c.Value.State.HasFlag(EAppState.running))
                {
                    c.Value.SetConsoleState(FormWindowState.Minimized);
                }
            }
        }

        private int CountRunning()
        {
            int i = 0;

            foreach (var c in this.controls)
                if (c.Value.State.HasFlag(EAppState.running))
                    i++;

            return i;
        }

        public static Screen Screen
        {
            get
            {
                return Screen.AllScreens[frmMain.current];
            }
        }

        public static int ConsoleWidth
        {
            get
            {
                Screen screen = Screen.AllScreens[frmMain.current];

                return (screen.Bounds.Width / 2);
            }
        }

        public static int ConsoleHeight
        {
            get
            {
                Screen screen = Screen.AllScreens[frmMain.current];

                return 400;
            }
        }

        private void btnArrangeCells_Click(object sender, EventArgs e)
        {
            this.Arrange(false);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Process p = null;

            foreach (var app in this.controls)
            {
                if(app.Value.State.HasFlag(EAppState.running))
                    app.Value.Close();
                //do
                //{
                //    p = AppUtils.Find(app.Value.ProcessName);

                //    if (p != null)
                //    {
                //        try
                //        {
                //            p.Kill();

                //            p = null;
                //        }
                //        finally { }
                //    }

                //} while (p != null);
            }
        }

        private void Arrange(bool oneColumn)
        {
            int running = this.CountRunning();

            if (running == 0) return;

            Screen primary = Screen.AllScreens.Where(x => x.Primary).First();

            Screen screen = frmMain.current > 0 ? Screen.AllScreens[frmMain.current] : Screen.FromControl(this);

            int i = 0, j = 0, r = 0, c = 0;
            int offsetX = primary.DeviceName == screen.DeviceName ? 0 : primary.Bounds.Width;

            int cols = oneColumn ? 1 : 2;

            int w =  (screen.Bounds.Width / cols);
            int h = (screen.Bounds.Height / (int)(Math.Ceiling((decimal) running/ cols)));

            foreach (var app in this.controls)
            {
                if (app.Value.State.HasFlag(EAppState.running))
                {
                    r = oneColumn ? i : i / 2;
                    c = oneColumn ? 0 : (i == 0 || i % 2 == 0) ? 0 : 1;

                    app.Value.SetConsolePosition(screen, new Rectangle(c * w + offsetX, r * h, w, h));

                    app.Value.SetConsoleState(FormWindowState.Normal);

                    i++;
                }
            }
        }

        private void btnArrangeRows_Click(object sender, EventArgs e)
        {
            this.Arrange(true);
        }
    }
}
