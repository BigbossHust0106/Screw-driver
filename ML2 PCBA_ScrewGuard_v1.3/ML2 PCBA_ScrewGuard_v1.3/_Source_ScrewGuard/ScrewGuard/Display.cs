using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;
namespace ScrewGuard
{
    internal static class Display
    {
        private static Bitmap ok;
        internal static void Update(Control state, Form main)
        {
            if (state.BackgroundImage == null || ReferenceEquals(state.BackgroundImage,ok)) return;
            try
            {
                var t = main.GetType().Assembly.GetType("ScrewUI.Properties.Resources");
                if (t == null) return;
                var prop = t.GetProperty("OK1", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
                if (prop != null && ReferenceEquals(state.BackgroundImage,prop.GetValue(null,null)))
                    state.BackgroundImage = BlueOK();
            }
            catch (Exception e) { Hooks.Log("OK image: " + e.Message); }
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
