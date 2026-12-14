using System;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ScrewBll;
using ScrewMotion;

namespace ScrewGuard
{
    // Only StartProcess, reached after CheckSN, can grant a cycle.
    public static partial class ScanGate
    {
        static volatile BackgroundWorker cycle;
        static volatile bool alarm;
        internal static bool AlarmOpen { get { return alarm; } }
        static bool online;
        static string pending, accepted;
        public static bool ConfirmCheck(bool passed)
        {
            accepted = passed ? pending : null;
            pending = null;
            return passed && !alarm && !string.IsNullOrWhiteSpace(accepted);
        }
        static Bitmap ok;
        internal static bool Authorized { get { var w = cycle; return !alarm && w != null && w.IsBusy; } }
        public static bool Restricted()
        {
            try { return alarm || GlobalData.IniStatusData.SystemData.EnableModel == 1; }
            catch { return true; }
        }

        // Used at every literal driver-enable write in this version of ScrewUI.
        public static int EnableValue()
        {
            if (!Restricted()) return 1;
            return Authorized && CardNet.NetSucceed && GlobalData.IniStatusData.SystemData.EnableScan ? 1 : 0;
        }

        public static void End()
        {
            cycle = null;
            pending = accepted = null;
            if (Restricted()) Block();
        }

        static void Block()
        {
            try
            {
                if (CardNet.NetSucceed)
                    SendToSlave.SetBaseValue(new BaseData(3927, new short[] { 0 }));
            }
            catch (Exception e) { Hooks.Log("AfterScan: block failed " + e.Message); }
        }

        // The UI thread owns cycle transitions. Only one idle I/O operation can
        // be outstanding. No scan may be accepted until it has returned.
        static Task idleIO;
        static bool forceBlock;
        static bool warned;
        static readonly System.Diagnostics.Stopwatch ioTime = new System.Diagnostics.Stopwatch();

        public static void ConnectionChanged()
        {
            cycle = null;
            pending = accepted = null;
            online = false;
            forceBlock = true;
            Monitor();
        }

        static bool Busy()
        {
            if (idleIO == null || idleIO.IsCompleted) return false;
            if (!warned && ioTime.ElapsedMilliseconds >= 2000)
            {
                warned = true;
                Startup.Log("Controller: waiting for idle I/O; scans blocked");
            }
            return true;
        }

        public static void Monitor()
        {
            try
            {
                if (!CardNet.NetSucceed) { online = false; cycle = null; pending = accepted = null; return; }
                if (!Restricted()) { cycle = null; online = true; forceBlock = false; return; }
                if (!online || !GlobalData.IniStatusData.SystemData.EnableScan)
                {
                    cycle = null;
                    pending = accepted = null;
                    forceBlock = true;
                }
                online = true;
                if (Authorized || Busy() || (!forceBlock && !Settings.AfterScanGuard)) return;
                bool blockFirst = forceBlock;
                forceBlock = false;
                warned = false;
                ioTime.Restart();
                idleIO = Task.Run(() => {
                    try
                    {
                        if (blockFirst) Block();
                        if (!Settings.AfterScanGuard || !CardNet.NetSucceed) return;
                        if (SendToSlave.GetAddressValue(3927) != 0 && Restricted() && !Authorized)
                        {
                            Block();
                            Hooks.Log("AfterScan: unexpected enable, block requested");
                        }
                    }
                    catch (Exception ex)
                    {
                        if (Restricted() && !Authorized) Block();
                        Hooks.Log("AfterScan: read failed " + ex.Message);
                    }
                });
            }
            catch (Exception ex) { End(); Hooks.Log("AfterScan: monitor failed " + ex.Message); }
        }

        internal static bool IdleReady()
        {
            if (!Restricted()) return true;
            if (Busy() && !idleIO.Wait(150)) return false;
            return !forceBlock && !Busy();
        }

        internal static bool Matches(string code)
        {
            var products = GlobalData.productDataList;
            if (products == null || products.ProductData == null || string.IsNullOrWhiteSpace(code)) return false;
            // The vendor takes the first matching entry, including an empty wildcard.
            var first = products.ProductData.FirstOrDefault(p => p != null &&
                code.IndexOf(p.DiscernCode ?? "", StringComparison.OrdinalIgnoreCase) >= 0);
            return first != null && !string.IsNullOrWhiteSpace(first.DiscernCode);
        }

        public static bool BeforeCheck(string code)
        {
            if (alarm || Authorized) return false;
            if (!IdleReady())
            {
                pending = accepted = null;
                Ui.Msg(Machine.Main as Form, "Waiting for controller. Rescan when ready.\nĐang chờ bộ điều khiển. Quét lại khi kết nối ổn định.", true);
                return false;
            }
            End();
            var sd = GlobalData.IniStatusData.SystemData;
            if (string.IsNullOrWhiteSpace(code) || (sd.ScanSelectTask && !Matches(code)))
            {
                Reject("Unknown product or empty SN / Mã sản phẩm không đúng hoặc thiếu SN");
                return false;
            }
            if (Restricted() && (!sd.EnableScan || !CardNet.NetSucceed || !PasswordStore.IsSet))
            {
                Ui.Msg(Machine.Main as Form, "Check scanner, controller and parameter password.\nKiểm tra chế độ quét mã, kết nối máy và mật khẩu cấu hình.", true);
                return false;
            }
            if (Restricted())
            {
                try
                {
                    if (SendToSlave.GetAddressValue(3927) != 0)
                        throw new InvalidOperationException("3927 != 0");
                }
                catch (Exception ex)
                {
                    Hooks.Log("AfterScan: cannot confirm idle block " + ex.Message);
                    Reject("Driver lock not confirmed. Stop and call ME. / Chưa xác nhận khóa máy. Dừng và gọi ME.");
                    return false;
                }
            }
            pending = code;
            return true;
        }

        public static void Start(BackgroundWorker worker)
        {
            string sn = accepted;
            accepted = null;
            if (alarm || worker.IsBusy) return;
            if (Restricted())
            {
                var data = GlobalData.IniStatusData;
                string code = Machine.Field<string>("codeSN");
                if (!IdleReady() || sn != code || data.CurrentUser == null || !data.SystemData.EnableScan || !CardNet.NetSucceed ||
                    string.IsNullOrWhiteSpace(code) || !PasswordStore.IsSet ||
                    (data.SystemData.ScanSelectTask && !Matches(code))) { End(); return; }
                online = true;
                cycle = worker;
            }
            try { worker.RunWorkerAsync(); }
            catch { End(); throw; }
        }

        public static DialogResult Reject(string detail)
        {
            if (alarm) return DialogResult.Cancel;
            alarm = true;
            End();
            Hooks.ClearSession();
            Hooks.Log("Scan rejected; password required");
            using (var dialog = new StationAlarm(detail))
            {
                dialog.ShowDialog(Machine.Main as Form);
                if (dialog.Verified) { alarm = false; Hooks.Log("Scan rejection acknowledged; rescan required"); }
            }
            return DialogResult.Cancel;
        }

        public static Bitmap BlueOK()
        {
            if (ok != null) return ok;
            ok = new Bitmap(480, 240);
            using (var g = Graphics.FromImage(ok))
            using (var font = new Font("Arial", 148, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var fmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.Clear(Color.FromArgb(0, 91, 205));
                g.DrawString("OK", font, Brushes.White, new RectangleF(0, 0, 480, 240), fmt);
            }
            return ok;
        }
    }

    internal sealed class StationAlarm : Form
    {
        internal bool Verified { get; private set; }
        internal static string RouteText(string detail)
        {
            var m = System.Text.RegularExpressions.Regex.Match(detail ?? "",
                @"next\s+station\s+is\s*:?\s*[-=]*>?\s*([^\^,\s]+).*?current\s+station\s+is\s*:?\s*([^\^,\s]+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline);
            if (!m.Success) return detail;
            return "Next station / Trạm cần đến: " + m.Groups[1].Value +
                   "\r\nCurrent station / Trạm hiện tại: " + m.Groups[2].Value + "\r\n" + detail;
        }
        internal StationAlarm(string detail)
        {
            Text = "Station check failed / Kiểm tra trạm không đạt";
            TopMost = true; ControlBox = false; StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Font = new Font("Segoe UI", 11);
            ClientSize = new Size(640, 294);
            Controls.Add(new Label { Bounds = new Rectangle(16,12,610,60), ForeColor = Color.DarkRed,
                Text = "Scan rejected. Check station and SN. Rescan after confirmation.\nMã bị từ chối. Kiểm tra trạm và SN. Quét lại sau khi xác nhận." });
            Controls.Add(new TextBox { Bounds = new Rectangle(16,74,606,78), Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, Text = RouteText(detail) });
            Controls.Add(Ui.Lbl("Parameter password / Mật khẩu cấu hình",16,158));
            var pwd = Ui.PwdBox(16,194,340);
            Controls.Add(pwd);
            var confirm = new Button { Text = "Confirm / Xác nhận", Bounds = new Rectangle(375,188,247,40) };
            Controls.Add(confirm);
            var error = new Label { Bounds = new Rectangle(16,236,610,55), ForeColor = Color.DarkRed };
            Controls.Add(error);
            AcceptButton = confirm;
            Shown += (s,e) => pwd.Focus();
            FormClosing += (s,e) => { if (!Verified && e.CloseReason != CloseReason.WindowsShutDown) e.Cancel = true; };
            confirm.Click += (s,e) => {
                if (PasswordStore.Verify(pwd.Text)) { Verified = true; Close(); return; }
                int seconds = PasswordStore.LockSecondsLeft;
                error.Text = !PasswordStore.IsSet ? T.NotSet : seconds > 0 ? T.Locked(seconds) : T.Wrong;
                pwd.Clear(); pwd.Focus();
            };
        }
    }
}
