using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
namespace ScrewGuardStatus
{
    static class Program
    {
        static bool done;
        static string path,stage="Loading / Đang mở";
        static Process parent;
        static readonly Stopwatch clock=Stopwatch.StartNew();
        [STAThread]
        static void Main(string[] args)
        {
            if(args.Length!=2) return;
            int pid;
            if(!int.TryParse(args[0],out pid)) return;
            try { parent=Process.GetProcessById(pid); } catch { return; }
            path=args[1];
            Application.EnableVisualStyles();
            using(parent) Progress();
        }
        static void Progress()
        {
            try
            {

                using(var window=new Form {Text="ScrewGuard 1.4 RC2", ClientSize=new Size(520,172),
                    StartPosition=FormStartPosition.CenterScreen, FormBorderStyle=FormBorderStyle.FixedDialog,
                    MaximizeBox=false, MinimizeBox=true, BackColor=Color.White})
                using(var timer=new System.Windows.Forms.Timer {Interval=200})
                using(var title=new Font("Segoe UI",13,FontStyle.Bold))
                using(var body=new Font("Segoe UI",10))
                {
                    var label=new Label {Bounds=new Rectangle(18,12,488,50), Font=title, ForeColor=Color.MidnightBlue};
                    var info=new Label {Bounds=new Rectangle(18,82,488,85), Font=body};
                    window.Controls.Add(label);
                    window.Controls.Add(info);
                    window.Controls.Add(new ProgressBar {Bounds=new Rectangle(18,62,480,8),Style=ProgressBarStyle.Marquee});
                    Action refresh=delegate {
                        try
                        {
                            if(parent.HasExited) { done=true; return; }
                            using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
                            using(var reader=new StreamReader(stream))
                            {
                                string line;
                                while((line=reader.ReadLine())!=null)
                                {
                                    if(line.EndsWith("STATUS_CLOSED")) { done=true; return; }
                                    int n=line.IndexOf(" ms  ");
                                    if(n>=0) stage=line.Substring(n+5);
                                }
                            }
                        }
                        catch(IOException) { }
                        label.Text=stage;
                        info.Text=(int)clock.Elapsed.TotalSeconds+" s   "+(clock.Elapsed.TotalSeconds<15
                          ? "Please wait / Vui lòng chờ"
                          : "Still waiting / Đang chờ. Không mở thêm bản thứ hai.\r\nSend log to ME / Gửi nhật ký cho ME:\r\n"+(path ?? "Log unavailable / Không ghi được nhật ký"));
                    };
                    refresh();
                    timer.Tick+=(s,e)=>{if(done) window.Close(); else refresh();};
                    timer.Start();
                    if(!done) Application.Run(window);
                }
            }
            catch(Exception) { Environment.ExitCode=1; }
        }

    }
}
