using System;
using System.Drawing;
using System.Globalization;
using System.Media;
using System.Windows.Forms;

namespace ScrewGuard
{
    /// <summary>
    /// Warning popup: stays on top, cannot be closed with X / Alt+F4; closing needs the parameter password.
    /// New warnings are appended to the same window. Production is not stopped.
    /// </summary>
    internal sealed class ControlLimitAlarm : Form
    {
        private static ControlLimitAlarm _open;
        private readonly ListBox _list;
        private bool _allowClose;

        public static bool IsOpen { get { return _open != null && !_open.IsDisposed; } }

        public static void Add(Form owner, string message)
        {
            if (!IsOpen)
            {
                _open = new ControlLimitAlarm();
                _open.Show(owner);
            }
            _open._list.Items.Add(message);
            _open._list.TopIndex = Math.Max(0, _open._list.Items.Count - 1);
            _open.Activate();
            try { SystemSounds.Exclamation.Play(); } catch { }
        }

        private ControlLimitAlarm()
        {
            Text = "CONTROL LIMIT / CẢNH BÁO GIỚI HẠN KIỂM SOÁT";
            ControlBox = false;                     // no X button
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            TopMost = true;
            ShowInTaskbar = true;
            BackColor = Color.FromArgb(255, 235, 156);
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(760, 330);

            Controls.Add(new Label
            {
                Text = "Torque outside control limits. Check tool and screw. Enter password.\nLực ngoài giới hạn kiểm soát. Kiểm tra máy và vít, rồi nhập mật khẩu.",
                Location = new Point(14, 10),
                Size = new Size(730, 48),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.DarkRed
            });
            _list = new ListBox { Location = new Point(14, 64), Size = new Size(730, 200), HorizontalScrollbar = true };
            Controls.Add(_list);
            var ack = new Button
            {
                Text = "Close / Nhập mật khẩu",
                Location = new Point(554, 276),
                Size = new Size(190, 40)
            };
            ack.Click += (s, e) =>
            {
                if (!PasswordPrompt.Ask(this)) return;
                Hooks.Log("ControlLimit: warning closed by " + Hooks.CurrentUserName() + " (" + _list.Items.Count + " item(s))");
                _allowClose = true;
                Close();
            };
            Controls.Add(ack);
            FormClosing += (s, e) =>
            {
                bool appExit = e.CloseReason == CloseReason.ApplicationExitCall || e.CloseReason == CloseReason.WindowsShutDown ||
                               e.CloseReason == CloseReason.FormOwnerClosing || e.CloseReason == CloseReason.TaskManagerClosing;
                if (!_allowClose && !appExit) e.Cancel = true;
            };
            FormClosed += (s, e) => { if (ReferenceEquals(_open, this)) _open = null; };
        }
    }

    /// <summary>Para > Control Limit: enable switch and Control Limit Lower/Upper per task, plus report folder.</summary>
    internal sealed class ControlLimitForm : Form
    {
        private readonly CheckBox _enable;
        private readonly DataGridView _grid;
        private readonly CheckBox _report;
        private readonly TextBox _reportPath;
        private readonly string _fmt;

        public ControlLimitForm()
        {
            Settings.Load();
            double f = Machine.Factor();
            int dec = Math.Max(0, Math.Min(4, (int)Math.Ceiling(-Math.Log10(f) - 1e-9)));
            _fmt = dec == 0 ? "0" : "0." + new string('0', dec);
            string unit = Machine.Units;

            Text = "Control Limit / Giới hạn kiểm soát";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(700, 470);

            _enable = new CheckBox
            {
                Text = "Enable alarm, password to close / Bật cảnh báo, nhập mật khẩu để đóng",
                Location = new Point(14, 12),
                AutoSize = true,
                Checked = Settings.ControlLimitEnabled
            };
            Controls.Add(_enable);
            Controls.Add(new Label
            {
                Text = "Blank = off / Để trống nếu không dùng. Unit / Đơn vị " + unit,
                Location = new Point(14, 40),
                Size = new Size(670, 22),
                ForeColor = Color.DimGray
            });

            _grid = new DataGridView
            {
                Location = new Point(14, 66),
                Size = new Size(672, 270),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.Columns.Add("task", "Task / Tác vụ");
            _grid.Columns.Add("slo", "LSL / Chuẩn dưới");
            _grid.Columns.Add("clo", "CL Lower / GH dưới");
            _grid.Columns.Add("chi", "CL Upper / GH trên");
            _grid.Columns.Add("shi", "USL / Chuẩn trên");
            foreach (DataGridViewColumn c in _grid.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            _grid.Columns[0].ReadOnly = _grid.Columns[1].ReadOnly = _grid.Columns[4].ReadOnly = true;
            _grid.Columns[2].DefaultCellStyle.BackColor = _grid.Columns[3].DefaultCellStyle.BackColor = Color.FromArgb(255, 242, 204);
            for (int t = 0; t < Machine.TaskCount; t++)
            {
                int lo, hi;
                bool spec = Machine.SpecTorque(t, out lo, out hi);
                int?[] cl = Settings.LimitsFor(t);
                _grid.Rows.Add(t, spec ? Show(lo) : "", cl[0].HasValue ? Show(cl[0].Value) : "", cl[1].HasValue ? Show(cl[1].Value) : "", spec ? Show(hi) : "");
            }
            Controls.Add(_grid);

            _report = new CheckBox
            {
                Text = "Export reports even if MES is off / Xuất báo cáo kể cả khi tắt MES",
                Location = new Point(14, 348),
                AutoSize = true,
                Checked = Settings.ReportEnabled
            };
            Controls.Add(_report);
            Controls.Add(new Label { Text = "Report folder / Nơi lưu", Location = new Point(14, 380), AutoSize = true });
            _reportPath = new TextBox { Location = new Point(250, 377), Width = 336, Text = Settings.ReportPath };
            Controls.Add(_reportPath);
            var browse = new Button { Text = "...", Location = new Point(592, 376), Size = new Size(40, 27) };
            browse.Click += (s, e) =>
            {
                using (var d = new FolderBrowserDialog { SelectedPath = Results.ReportRoot })
                    if (d.ShowDialog(this) == DialogResult.OK) _reportPath.Text = d.SelectedPath;
            };
            Controls.Add(browse);
            Controls.Add(new Label { Text = "Default / Mặc định " + Results.ReportRoot, Location = new Point(14, 404), Size = new Size(670, 20), ForeColor = Color.DimGray });

            var save = new Button { Text = "Save / Lưu", Location = new Point(486, 428), Size = new Size(96, 32) };
            save.Click += OnSave;
            var cancel = new Button { Text = T.Cancel, Location = new Point(590, 428), Size = new Size(96, 32), DialogResult = DialogResult.Cancel };
            Controls.Add(save);
            Controls.Add(cancel);
            CancelButton = cancel;
        }

        private string Show(int raw) { return Machine.TorqueToShow(raw).ToString(_fmt, CultureInfo.InvariantCulture); }

        private static bool TryNum(object cell, out double? v)
        {
            v = null;
            string s = Convert.ToString(cell ?? "").Trim().Replace(',', '.');
            if (s == "") return true;
            double d;
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out d) || d < 0) return false;
            v = d;
            return true;
        }

        private void OnSave(object sender, EventArgs e)
        {
            _grid.EndEdit();
            var limits = new System.Collections.Generic.Dictionary<int, int?[]>();
            for (int t = 0; t < _grid.Rows.Count; t++)
            {
                double? lo, hi;
                if (!TryNum(_grid.Rows[t].Cells[2].Value, out lo) || !TryNum(_grid.Rows[t].Cells[3].Value, out hi))
                {
                    Ui.Msg(this, "Task " + t + ": invalid number / Số không hợp lệ", true);
                    return;
                }
                int? rlo = lo.HasValue ? Machine.ShowToRaw(lo.Value) : (int?)null;
                int? rhi = hi.HasValue ? Machine.ShowToRaw(hi.Value) : (int?)null;
                int slo, shi;
                bool spec = Machine.SpecTorque(t, out slo, out shi);
                if (rlo.HasValue && rhi.HasValue && rlo.Value >= rhi.Value)
                {
                    Ui.Msg(this, "Task " + t + ": CL Lower < CL Upper / Giới hạn dưới phải nhỏ hơn giới hạn trên", true);
                    return;
                }
                if (spec && ((rlo.HasValue && (rlo.Value < slo || rlo.Value > shi)) || (rhi.HasValue && (rhi.Value > shi || rhi.Value < slo))))
                {
                    Ui.Msg(this, "Task " + t + ": CL outside spec / Giới hạn ngoài tiêu chuẩn " + Show(slo) + " ~ " + Show(shi), true);
                    return;
                }
                if (rlo.HasValue || rhi.HasValue) limits[t] = new[] { rlo, rhi };
            }
            if (!PasswordPrompt.Ask(this)) return;
            Settings.ControlLimitEnabled = _enable.Checked;
            Settings.ControlLimits.Clear();
            foreach (var kv in limits) Settings.ControlLimits[kv.Key] = kv.Value;
            Settings.ReportEnabled = _report.Checked;
            Settings.ReportPath = _reportPath.Text.Trim();
            try
            {
                Settings.Save();
            }
            catch (Exception ex)
            {
                Ui.Msg(this, T.SaveFail + ex.Message, true);
                return;
            }
            Hooks.Log("ControlLimit: settings saved by " + Hooks.CurrentUserName() + " enabled=" + (_enable.Checked ? 1 : 0) + " tasks=" + limits.Count +
                      " report=" + (_report.Checked ? 1 : 0));
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
