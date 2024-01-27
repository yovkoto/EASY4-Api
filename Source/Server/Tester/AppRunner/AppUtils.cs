namespace AppRunner
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class AppUtils
    {
        [System.Runtime.InteropServices.DllImport("User32.dll")]
        private static extern bool SetForegroundWindow(IntPtr handle);

        [System.Runtime.InteropServices.DllImport("User32.dll")]
        private static extern bool ShowWindow(IntPtr handle, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("User32.dll")]
        private static extern bool IsIconic(IntPtr handle);

        [System.Runtime.InteropServices.DllImport("User32.dll", EntryPoint = "FindWindow", SetLastError = true)]
        private static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeConsole();

        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        private static extern IntPtr GetForegroundWindow();

        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        static extern int SetWindowText(IntPtr hWnd, string text);

        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        // Callback Declaration
        public delegate bool EnumWindowsCallback(IntPtr hwnd, int lParam);
        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        private static extern int EnumWindows(EnumWindowsCallback callPtr, int lParam);
        [System.Runtime.InteropServices.DllImport("User32.dll", SetLastError = true)]
        internal static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
        private enum ProcessDPIAwareness
        {
            ProcessDPIUnaware = 0,
            ProcessSystemDPIAware = 1,
            ProcessPerMonitorDPIAware = 2
        }

        [System.Runtime.InteropServices.DllImport("shcore.dll", SetLastError = true)]
        private static extern int SetProcessDpiAwareness(ProcessDPIAwareness value);

        [Flags]
        public enum ProcessAccessFlags : uint
        {
            All = 0x001F0FFF,
            Terminate = 0x00000001,
            CreateThread = 0x00000002,
            VirtualMemoryOperation = 0x00000008,
            VirtualMemoryRead = 0x00000010,
            VirtualMemoryWrite = 0x00000020,
            DuplicateHandle = 0x00000040,
            CreateProcess = 0x000000080,
            SetQuota = 0x00000100,
            SetInformation = 0x00000200,
            QueryInformation = 0x00000400,
            QueryLimitedInformation = 0x00001000,
            Synchronize = 0x00100000
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, int processId);

        public static void SetDpiAwareness()
        {
            try
            {
                if (Environment.OSVersion.Version.Major >= 6)
                {
                    SetProcessDpiAwareness(ProcessDPIAwareness.ProcessPerMonitorDPIAware);
                }
            }
            catch (EntryPointNotFoundException)//this exception occures if OS does not implement this API, just ignore it.
            {
            }
        }

        public static Process Find(string name)
        {
            //here we're going to get a list of all running processes on
            //the computer
            foreach (Process clsProcess in Process.GetProcesses())
            {
                if (!clsProcess.ProcessName.ToLower().StartsWith("light"))
                    continue;

                //now we're going to see if any of the running processes
                //match the currently running processes. Be sure to not
                //add the .exe to the name you provide, i.e: NOTEPAD,
                //not NOTEPAD.EXE or false is always returned even if
                //notepad is running.
                //Remember, if you have the process running more than once, 
                //say IE open 4 times the loop thr way it is now will close all 4,
                //if you want it to just close the first one it finds
                //then add a return; after the Kill

                //System.Diagnostics.Trace.WriteLine("Running: " + clsProcess.ProcessName);

                if (clsProcess.ProcessName.Contains(name.Replace(".exe", "")))
                {
                    //if the process is found to be running then we
                    //return a true
                    return clsProcess;
                }
            }
            //otherwise we return a false
            return null;
        }

        private IntPtr handle;

        const int SW_RESTORE = 9;

        public static void Focus(Process process)
        {
            //var hProc = OpenProcess(ProcessAccessFlags.All, false, process.Id);

            //SetForegroundWindow(hProc);

            //ShowWindow(hProc, SW_RESTORE);

            //return;
            //// Have to declare a delegate so that a thunk is created, so that win32 may call us back.
            //EnumWindowsCallback callBackFn = new EnumWindowsCallback(ReportWindow);

            //EnumWindows(callBackFn, 0);

            

            ////https://stackoverflow.com/questions/1277563/how-do-i-get-the-handle-of-a-console-applications-window
            //System.Threading.Thread.Sleep(100);

            //process.Refresh();

            //var ip = FindWindowByCaption(IntPtr.Zero, process.ProcessName);

            //SetForegroundWindow(process.Handle);

            //ShowWindow(process.Handle, SW_RESTORE);
        }

        public static void Launch(string dir, string url)
        {
            try
            {
                Process process = new Process();

                var exeFile = System.IO.Path.Combine(System.IO.Path.GetFullPath(System.IO.Path.GetDirectoryName(dir)),
                    System.IO.Path.GetFileName(dir));

                process.StartInfo.FileName = exeFile;
                process.StartInfo.Arguments = "-n --environment=Development --urls=" + url;
                process.StartInfo.WorkingDirectory = System.IO.Path.GetDirectoryName(dir);
                process.StartInfo.WindowStyle = ProcessWindowStyle.Normal;
                process.StartInfo.UseShellExecute = false;
                process.Start();

                SetWindowText(process.MainWindowHandle, url);
                //AttachConsole(process.Id);
            }
            finally { }
        }

        public static bool ReportWindow(IntPtr hwnd, int lParam)
        {
            uint processId = 0;

            uint threadId = GetWindowThreadProcessId(hwnd, out processId);

            if (processId == 23272)  //23272: another program pid
            {
                Console.WriteLine(string.Format("Enumerated Window Handle 0x{0:X8}, Process {1}, Thread {2}", hwnd.ToInt32(), processId, threadId));

                MoveWindow(hwnd, 100, 100, 800, 600, true);
            }

            return true;
        }
    }
}
