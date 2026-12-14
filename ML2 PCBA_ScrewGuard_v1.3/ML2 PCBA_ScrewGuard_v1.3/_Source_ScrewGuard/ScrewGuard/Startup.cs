using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace ScrewGuard
{
    public static class Startup
    {
        static readonly Stopwatch clock = Stopwatch.StartNew();
        static readonly object logSync = new object();
        static volatile bool done;
        static string path;
        public static void Begin()
        {
            string root = AppDomain.CurrentDomain.BaseDirectory;
            foreach (var dir in new[] { Path.Combine(root,"Logs"), Path.Combine(Path.GetTempPath(),"ScrewGuard") })
            {
                try
                {
                    Directory.CreateDirectory(dir);
                    var file = Path.Combine(dir,"Startup.log");
                    File.WriteAllText(file, DateTime.Now.ToString("s")+" ScrewGuard 1.4 RC2\r\n");
                    path = file;
                    break;
                }
                catch { }
            }
            Report("Loading / Nạp chương trình");
        }

        public static void Report(string step)
        {
            Log(step);
        }

        internal static void Log(string text)
        {
            if (path == null) return;
            try
            {
                lock(logSync)
                    File.AppendAllText(path, clock.ElapsedMilliseconds.ToString().PadLeft(7)+" ms  "+text+"\r\n");
            }
            catch { }
        }

        // A separate process avoids installing a second WinForms message loop in ScrewUI.
        public static void Display()
        {
            if(path==null) return;
            int pid=Process.GetCurrentProcess().Id;
            ThreadPool.QueueUserWorkItem(delegate {
                Thread.Sleep(350);
                if(done) return;
                try
                {
                    string exe=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ScrewGuard_Status.exe");
                    var info=new ProcessStartInfo(exe,pid+" \""+path+"\"") {UseShellExecute=false};
                    using(var process=Process.Start(info)) { }
                }
                catch(Exception e) { Log("Status window: "+e.GetType().Name); }
            });
        }

        public static void Finish()
        {
            if(done) return;
            done=true;
            Log("STATUS_CLOSED");
        }
    }
}
