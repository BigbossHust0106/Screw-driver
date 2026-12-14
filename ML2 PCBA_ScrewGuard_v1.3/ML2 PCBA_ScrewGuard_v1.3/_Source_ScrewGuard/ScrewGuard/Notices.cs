using System;
using System.Windows.Forms;

namespace ScrewGuard
{
    public static partial class ScanGate
    {
        // The vendor tests for FALSE in the raw MES reply. Also reject empty and mixed-case failures.
        public static bool MesRejected(string reply, string marker)
        {
            // Only an affirmative MES response can authorize a cycle.
            string status = (reply ?? "").Split('^')[0].Trim();
            return !string.Equals(status, "TRUE", StringComparison.OrdinalIgnoreCase) || reply.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0
                || reply.IndexOf("MES_connect_failed", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static DialogResult Notice(string text)
        {
            return MessageBox.Show(Translate(text), T.Info);
        }
        public static DialogResult Question(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(Translate(text), T.Info, buttons, icon);
        }
        public static string Translate(string text)
        {
            switch((text ?? "").Trim())
            {
                case "Sure to delete the task": case "是否删除任务":
                    return "Delete task? / Xóa tác vụ?";
                case "Sure to delete the selection": case "是否删除选择项":
                    return "Delete selection? / Xóa mục đã chọn?";
                case "Please release the button after the electric batch is completed": case "请在电批打完后再松开按钮":
                    return "Release the trigger after tightening. / Chỉ nhả cò sau khi siết xong.";
                case "Login":
                case "请登录":
                    return "Login\nVui lòng đăng nhập";
                case "Please log in to MES":
                case "请先登录MES":
                    return "Please log in to MES\nVui lòng đăng nhập MES trước";
                case "No points":
                case "没有螺丝点位，请添加":
                    return "No points\nChưa khai báo vị trí vít";
                case "No product please new":
                case "当前编码产品没有存档，请手动添加后再扫码":
                    return "No product please new\nChưa khai báo sản phẩm";
                case "Match code exist":
                case "产品识别码已存在":
                    return "Match code exist\nMã nhận diện đã tồn tại";
                case "Save failed":
                case "保存失败":
                    return "Save failed\nLưu thất bại";
                case "Save successful":
                case "保存成功":
                    return "Save successful\nĐã lưu";
                case "Project opening failed":
                case "工程打开失败":
                    return "Project opening failed\nKhông mở được dự án";
                case "Incorrect data format":
                case "数据格式不正确":
                    return "Incorrect data format\nSai định dạng dữ liệu";
                case "The file has been modified":
                case "文件被修改":
                    return "The file has been modified\nTệp đã thay đổi";
                case "Invalid login information, wrong user name or password":
                case "无效登录信息,用户名或密码错误":
                case "用户名或密码错误，请输入正确的用户名和密码":
                    return "Invalid login information, wrong user name or password\nSai tên đăng nhập hoặc mật khẩu";
                case "The program has been run":
                case "程序已运行":
                    return "The program has been run\nChương trình đang chạy";
                case "Not find":
                case "设备不存在":
                    return "Not find\nKhông tìm thấy thiết bị";
                case "Please input a password ...":
                case "请输入密码...":
                case "请输入密码":
                case "Please input password":
                case "Input pwd":
                    return "Please input a password ...\nVui lòng nhập mật khẩu";
                case "Input name":
                case "请输入用户名":
                case "请输入用户名...":
                    return "Input name\nNhập tên người dùng";
                case "Input number":
                case "请输入工号...":
                    return "Input number\nNhập mã nhân viên";
                case "Select type":
                case "请选择用户类型":
                    return "Select type\nChọn loại tài khoản";
                case "Please select a task first":
                case "请选择任务再操作":
                    return "Please select a task first\nVui lòng chọn tác vụ trước";
                case "Out of range":
                case "超出范围，请重新填入":
                    return "Out of range\nNgoài phạm vi cho phép";
                case "NULL":
                case "输入为空":
                    return "NULL\nChưa nhập dữ liệu";
                case "Error":
                case "错误":
                case "System error":
                    return "Error\nĐã xảy ra lỗi";
                case "Input":
                    return "Input\nVui lòng nhập dữ liệu";
                case "OK":
                case "Succeed":
                    return "OK\nThành công";
                case "Fail":
                    return "Fail\nThất bại";
                case "Please enter the project name and code":
                    return "Please enter the project name and code\nNhập tên và mã dự án";
                case "Please enter valid Current Password":
                case "初始密码错误":
                    return "Please enter valid Current Password\nMật khẩu hiện tại không đúng";
                case "Enter new password":
                case "请输入新密码":
                    return "Enter new password\nNhập mật khẩu mới";
                case "Enter current password":
                case "请输入初始密码":
                    return "Enter current password\nNhập mật khẩu hiện tại";
                case "Password changed":
                case "成功修改密码":
                    return "Password changed\nĐã đổi mật khẩu";
                case "上一颗螺丝":
                case "Sure to back":
                    return "Sure to back\nXác nhận quay lại?";
                case "清空记录":
                case "Sure to clear all records":
                    return "Sure to clear all records\nXóa toàn bộ bản ghi?";
                case "确定清零":
                case "Sure to clear count":
                    return "Sure to clear count\nĐặt lại bộ đếm?";
                case "是否关闭窗体":
                case "Sure to close the form":
                    return "Sure to close the form\nĐóng cửa sổ?";
                case "确认删除":
                case "Sure to delete":
                    return "Sure to delete\nXác nhận xóa?";
                case "删除当日记录":
                case "Sure to delete the record":
                    return "Sure to delete the record\nXóa bản ghi này?";
                case "下一颗螺丝":
                case "Sure to next":
                    return "Sure to next\nChuyển sang bước tiếp theo?";
                case "确认恢复出厂设置":
                case "Sure to recovery":
                    return "Sure to recovery\nKhôi phục cài đặt?";
                case "确定重载过程":
                case "Sure to reload process":
                    return "Sure to reload process\nTải lại quy trình?";
                case "确定终止过程":
                case "Sure to stop the process":
                    return "Sure to stop the process\nDừng quy trình?";
                case "锁付流程未结束":
                case "Running":
                    return "Running\nĐang chạy";
                case "产品已经锁付过":
                case "The product has already been Tightened":
                    return "The product has already been Tightened\nSản phẩm đã được bắt vít";
            }
            if ((text ?? "").StartsWith("Login failed")) return "Login failed / Đăng nhập thất bại\n" + text;
            if ((text ?? "").Contains("save_tst_data")) return "MES upload / Gửi dữ liệu MES\n" + text;
            return "Controller message / Thông báo từ máy\n" + text;
        }
    }
}
