// Build a separate guarded payload. The vendor file remains untouched.
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Mono.Cecil;
using Mono.Cecil.Cil;
class BuildUI
{
    static void Main(string[] args)
    {
        using (var sha = SHA256.Create())
            if (BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(args[0]))).Replace("-","").ToLowerInvariant()
                != "2b4bb58a511585b8a8e1bcda7d7ebb57daedcc09c64a9ca4d47400a3ee1b5412")
                throw new InvalidDataException("Unexpected ScrewUI.exe version");
        var ui = ModuleDefinition.ReadModule(args[0]);
        var guard = ModuleDefinition.ReadModule(args[1]);
        var gate = guard.GetType("ScrewGuard.ScanGate");
        Func<string,MethodReference> hook = name => ui.ImportReference(gate.Methods.Single(x=>x.Name==name));
        var boot=guard.GetType("ScrewGuard.Startup");
        Func<string,MethodReference> trace=name=>ui.ImportReference(boot.Methods.Single(x=>x.Name==name));
        int markers=0;
        int confirmations=0, replies=0, messages=0, enables=0, rejects=0, boxes=0, starts=0, denied=0, checks=0, ends=0, images=0;
        foreach (var m in ui.GetTypes().SelectMany(t=>t.Methods).Where(x=>x.HasBody))
        {
            var il=m.Body.GetILProcessor();
            var first=m.Body.Instructions.First();
            bool main=m.DeclaringType.FullName=="ScrewUI.FormMain";
            if(main && (m.Name=="NoScanCode" || m.Name=="RestartProcess"))
            {
                il.InsertBefore(first,il.Create(OpCodes.Call,hook("Restricted")));
                il.InsertBefore(first,il.Create(OpCodes.Brfalse,first));
                il.InsertBefore(first,il.Create(OpCodes.Call,hook("End")));
                il.InsertBefore(first,il.Create(OpCodes.Ret));
                denied++;
            }
            if(main && m.Name=="CheckSN")
            {
                il.InsertBefore(first,il.Create(OpCodes.Ldarg_1));
                il.InsertBefore(first,il.Create(OpCodes.Call,hook("BeforeCheck")));
                il.InsertBefore(first,il.Create(OpCodes.Brtrue,first));
                il.InsertBefore(first,il.Create(OpCodes.Ldc_I4_0));
                il.InsertBefore(first,il.Create(OpCodes.Ret));
                var ret=m.Body.Instructions.Last();
                if(ret.OpCode!=OpCodes.Ret) throw new InvalidDataException();
                il.InsertBefore(ret,il.Create(OpCodes.Call,hook("ConfirmCheck")));
                confirmations++;
                checks++;
            }
            if(main && (m.Name=="ThreadProcess_RunWorkerCompleted" || m.Name=="tlssll_ControllerStatus_TextChanged"))
            {
                il.InsertBefore(first,il.Create(OpCodes.Call,hook(m.Name=="ThreadProcess_RunWorkerCompleted" ? "End" : "ConnectionChanged")));
                ends++;
            }
            foreach(var i in m.Body.Instructions.ToArray())
            {
                if(main && i.OpCode==OpCodes.Ldc_I4 && (int)i.Operand==3927)
                {
                    var store=i.Next.Next.Next.Next.Next.Next;
                    if(store.OpCode==OpCodes.Stelem_I2 && store.Previous.OpCode==OpCodes.Ldc_I4_1)
                    {
                        store.Previous.OpCode=OpCodes.Call;
                        store.Previous.Operand=hook("EnableValue");
                        enables++;
                    }
                }
                var r=i.Operand as MethodReference;
                if(r==null) continue;
                bool entry=m.DeclaringType.FullName=="ScrewUI.Program" && m.Name=="Main";
                if(entry || (main && (m.Name==".ctor" || m.Name=="FormMain_Load")))
                {
                    string label=null;
                    switch(r.Name)
                    {
                        case "GetProcessesByName": label="Process check / Kiểm tra tiến trình"; break;
                        case "InitializeData": label="SQLite / Đọc cấu hình và sản phẩm"; break;
                        case "InitializeComponent": label="Controls / Tạo giao diện"; break;
                        case "IntializeComm": label="Controller / Kết nối bộ điều khiển"; break;
                        case "UnitDataBinding": label="Parameters / Nạp thông số"; break;
                        case "InitProduct": label="Product / Nạp ảnh và vị trí vít"; break;
                        case "IntializeScanPort": label="Scanner / Kết nối máy quét"; break;
                        case "IntializeEncoder": label="Encoder / Kết nối bộ mã hóa"; break;
                        case "IntializeChannelPort": label="Channel / Mở cổng giao tiếp"; break;
                        case "InitializationProcess": label="Process / Chuẩn bị chu trình"; break;
                        case "AutoUserLogin": label="Login / Đăng nhập"; break;
                    }
                    if(label!=null)
                    {
                        il.InsertBefore(i,il.Create(OpCodes.Ldstr,label));
                        il.InsertBefore(i,il.Create(OpCodes.Call,trace("Report")));
                        markers++;
                    }
                }
                if(main && m.Name=="StartProcess" && r.Name=="RunWorkerAsync")
                {
                    i.OpCode=OpCodes.Call; i.Operand=hook("Start"); starts++;
                }
                if((m.DeclaringType.FullName=="ScrewUI.FormMessage" || m.DeclaringType.FullName=="ScrewUI.FormLock") && m.Name==".ctor" && r.Name=="AppendText" && i.Previous.OpCode==OpCodes.Ldarg_2)
                {
                    il.InsertBefore(i,il.Create(OpCodes.Call,hook("Translate"))); messages++;
                }
                if(r.Name=="get_OK1") { i.Operand=hook("BlueOK"); images++; }
                if(main && m.Name=="CheckSN" && r.Name=="Contains" && i.Previous.OpCode==OpCodes.Ldstr && (string)i.Previous.Operand=="FALSE")
                {
                    i.OpCode=OpCodes.Call; i.Operand=hook("MesRejected"); replies++;
                }
                if(r.DeclaringType.FullName=="System.Windows.Forms.MessageBox" && r.Name=="Show")
                {
                    if(main && m.Name=="CheckSN") { i.Operand=hook("Reject"); rejects++; }
                    else { i.Operand=hook(r.Parameters.Count==1?"Notice":"Question"); boxes++; }
                }
            }
            // Added calls can exceed the signed byte displacement of short branches.
            if(m.Body.Instructions.Any(x=>x.Operand is MethodReference && new[]{"EnableValue","Report","Display"}.Contains(((MethodReference)x.Operand).Name)))
                foreach(var i in m.Body.Instructions.Where(x=>x.OpCode.OperandType==OperandType.ShortInlineBrTarget))
                    i.OpCode=(OpCode)typeof(OpCodes).GetField(i.OpCode.Code.ToString().Replace("_S","")).GetValue(null);
        }
        Console.WriteLine("Enable={0}, station={1}, dialogs={2}, starts={3}, alternate starts={4}, checks={5}, ends={6}, OK={7}",enables,rejects,boxes,starts,denied,checks,ends,images);
        if(confirmations!=1 || replies!=1 || messages!=2 || enables!=7 || rejects!=3 || boxes!=166 || starts!=1 || denied!=2 || checks!=1 || ends!=2 || images!=1)
            throw new InvalidDataException("Incomplete integration");
        if(markers!=11) throw new InvalidDataException("Startup markers: "+markers);
        ui.Write(args[2]);
    }
}
