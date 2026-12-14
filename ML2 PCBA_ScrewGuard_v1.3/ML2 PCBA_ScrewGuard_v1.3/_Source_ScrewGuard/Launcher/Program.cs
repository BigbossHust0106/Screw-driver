using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace ScrewUIGuard
{
    /// <summary>
    /// Starts the guarded copy of ScrewUI in this process and attaches ScrewGuard to it.
    /// Must be in the same folder as ScrewUI.exe.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            bool owner;
            using(var mutex = new System.Threading.Mutex(true, "Local\\ScrewGuard_ML2", out owner))
            {
                if (!owner)
                {
                    MessageBox.Show("Already running / ScrewGuard đang chạy.", "ScrewGuard");
                    return 1;
                }
                try { return Run(args); }
                finally { ScrewGuard.Startup.Finish(); mutex.ReleaseMutex(); }
            }
        }

        private static int Run(string[] args)
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            Directory.SetCurrentDirectory(dir);            // ScrewUI uses paths relative to its folder
            ScrewGuard.Startup.Begin();
            ScrewGuard.Startup.Display();
            string exe = Path.Combine(dir, "ScrewUI.Guarded.bin");
            if (!File.Exists(exe))
            {
                MessageBox.Show("Missing guarded payload / Thiếu ScrewUI.Guarded.bin\n" + dir, "ScrewUI Guard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
            ScrewGuard.Startup.Report("Checking running applications / Kiểm tra ứng dụng đang mở");
            if (Process.GetProcessesByName("ScrewUI").Length > 0)
            {
                MessageBox.Show("ScrewUI or ScrewUI Guard is already running.\nClose it first.\nHãy đóng ScrewUI đang chạy trước.",
                                "ScrewUI Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 1;
            }
            MethodInfo main;
            try
            {
                ScrewGuard.Startup.Report("Loading UI / Nạp giao diện");
                Assembly asm = Assembly.LoadFrom(exe);
                Type prog = asm.GetType("ScrewUI.Program", true);
                main = prog.GetMethod("Main", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                if (main == null) throw new MissingMethodException("ScrewUI.Program", "Main");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load guarded UI / Không tải được giao diện bảo vệ\n" + ex.Message, "ScrewUI Guard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
            ScrewGuard.Launch.Install();                   // attaches when ScrewUI's main window is up
            try
            {
                ScrewGuard.Startup.Report("Entering ScrewUI / Khởi tạo ScrewUI");
                main.Invoke(null, main.GetParameters().Length == 0 ? null : new object[] { args });
            }
            catch (TargetInvocationException ex)
            {
                ScrewGuard.Startup.Finish();
                ScrewGuard.Startup.Report("Startup error: " + (ex.InnerException ?? ex).GetType().Name);
                MessageBox.Show("Startup error / Lỗi khởi động\n" + (ex.InnerException ?? ex).ToString(), "ScrewUI Guard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }
            return 0;
        }
    }
}
