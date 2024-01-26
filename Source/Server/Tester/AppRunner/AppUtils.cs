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

        [System.Runtime.InteropServices.DllImport("User32.dll")]
        private static extern IntPtr FindWindowByCaption(IntPtr ZeroOnly, string lpWindowName);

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

                System.Diagnostics.Trace.WriteLine("Running: " + clsProcess.ProcessName);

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
            return;

            //https://stackoverflow.com/questions/1277563/how-do-i-get-the-handle-of-a-console-applications-window
            System.Threading.Thread.Sleep(100);

            process.Refresh();

            var ip = FindWindowByCaption(IntPtr.Zero, process.ProcessName);

            SetForegroundWindow(ip);

            ShowWindow(process.MainWindowHandle, SW_RESTORE);
        }
    }
}
