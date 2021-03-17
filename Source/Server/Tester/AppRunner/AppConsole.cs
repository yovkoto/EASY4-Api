using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace AppRunner
{
    public partial class AppConsole : UserControl
    {
        /*
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeConsole();

        [DllImport("kernel32", SetLastError = true)]
        static extern bool AttachConsole(int dwProcessId);

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);
        */  
        public AppConsole()
        {
            InitializeComponent();
        }

        public void create()
        {
            //Get a pointer to the forground window.  The idea here is that
            //IF the user is starting our application from an existing console
            //shell, that shell will be the uppermost window.  We'll get it
            //and attach to it
            //IntPtr ptr = GetForegroundWindow();

            //int u;

            //GetWindowThreadProcessId(ptr, out u);

            //Process process = Process.GetProcessById(u);


            //AllocConsole();

            //AttachConsole(process.Id);

            //Console.WriteLine(@"hello. It looks like you double clicked me to start
            //       AND you want console mode.  Here's a new console.");
            //Console.WriteLine("press any key to continue ...");
            //Console.ReadLine();
        }
    }
}
