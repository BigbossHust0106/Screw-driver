namespace ScrewGuard
{
    internal static class T
    {
        internal static string S(string en, string vi) { return en + " / " + vi; }
        public const string PromptTitle = "Parameter password / Mật khẩu cấu hình";
        public const string PromptText = "Enter password / Nhập mật khẩu cấu hình";
        public const string Ok = "OK / Đồng ý";
        public const string Cancel = "Cancel / Hủy";
        public const string Wrong = "Wrong password / Sai mật khẩu";
        public const string NotSet = "Set password in Develop > Parameter password.\nCần đặt mật khẩu trong Develop > Parameter password.";
        public const string ChangeButton = "Password / Mật khẩu";
        public const string ChangeTitle = "Change password / Đổi mật khẩu cấu hình";
        public const string OldPwd = "Old / Mật khẩu cũ";
        public const string NewPwd = "New / Mật khẩu mới";
        public const string Confirm = "Confirm / Nhập lại";
        public const string Hold = "Hold 3 s / Giữ 3 giây để lưu";
        public const string Holding = "Hold / Tiếp tục giữ";
        public const string NoOldYet = "Not set / Chưa đặt";
        public const string TooShort = "Minimum 4 characters / Tối thiểu 4 ký tự";
        public const string Mismatch = "Passwords differ / Mật khẩu không khớp";
        public const string Saved = "Password saved / Đã lưu mật khẩu";
        public const string SaveFail = "Save failed / Lưu thất bại. ";
        public const string Info = "Information / Thông báo";
        public static string Locked(int s) { return "Too many attempts / Sai quá số lần. Retry / Thử lại sau " + s + " s."; }
    }
}
