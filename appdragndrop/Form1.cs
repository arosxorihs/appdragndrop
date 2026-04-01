using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Management;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;

namespace appdragndrop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitApp();
        }

        private async void InitApp()
        {
            await webViewBlockly.EnsureCoreWebView2Async(null);

            // 1. PHẢI BẬT KÊNH LẮNG NGHE TRƯỚC 
            webViewBlockly.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

            // 2. MỚI BẮT ĐẦU MỞ TRANG WEB LÊN
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebUI", "index.html");
            webViewBlockly.CoreWebView2.Navigate(path);

            SetupArduinoCLI();
        }

        // HÀM TỔNG ĐÀI: Xử lý yêu cầu từ Web gửi sang
        private void CoreWebView2_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();

            if (message == "GET_PORTS")
            {
                SendPortsToWeb(); // Nếu Web đòi danh sách cổng USB
            }
            else if (message.StartsWith("UPLOAD:"))
            {
                // Nếu Web gửi lệnh nạp: UPLOAD:Cổng_COM|Nội_dung_Code
                string data = message.Substring(7);
                int separatorIndex = data.IndexOf('|');
                if (separatorIndex > 0)
                {
                    string port = data.Substring(0, separatorIndex);
                    string code = data.Substring(separatorIndex + 1);
                    UploadCode(port, code);
                }
            }
        }

        // Gửi danh sách cổng USB ngược lại cho Web hiển thị
        private async void SendPortsToWeb()
        {
            List<string> ports = new List<string>();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Caption LIKE '%(COM%)'"))
                {
                    foreach (var port in searcher.Get()) ports.Add(port["Caption"].ToString());
                }
            }
            catch { }

            // Chuyển thành chuỗi mảng JavaScript và gọi hàm updatePortsList bên HTML
            string jsArray = "['" + string.Join("','", ports) + "']";
            if (ports.Count == 0) jsArray = "[]";
            await webViewBlockly.ExecuteScriptAsync($"updatePortsList({jsArray});");
        }

        private async void SetupArduinoCLI()
        {
            string cliPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "arduino-cli.exe");
            if (!File.Exists(cliPath)) return;

            await Task.Run(() => {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo { FileName = cliPath, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, UseShellExecute = false };
                    psi.Arguments = "core update-index"; Process.Start(psi).WaitForExit();
                    psi.Arguments = "core install arduino:avr"; Process.Start(psi).WaitForExit();
                }
                catch { }
            });
        }

        private async void UploadCode(string comPort, string code)
        {
            if (!comPort.Contains("(COM")) { MessageBox.Show("Cổng COM không hợp lệ!"); return; }

            string portName = comPort.Substring(comPort.IndexOf("(COM") + 1).Replace(")", "");
            string sketchPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp_sketch");
            if (!Directory.Exists(sketchPath)) Directory.CreateDirectory(sketchPath);
            File.WriteAllText(Path.Combine(sketchPath, "temp_sketch.ino"), code);

            string cliPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tools", "arduino-cli.exe");
            string arguments = $"compile --upload -p {portName} --fqbn arduino:avr:uno \"{sketchPath}\"";

            try
            {
                await Task.Run(() => {
                    Process proc = new Process { StartInfo = new ProcessStartInfo { FileName = cliPath, Arguments = arguments, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, UseShellExecute = false } };
                    proc.Start(); proc.WaitForExit();
                });
                MessageBox.Show("Nạp code thành công!", "Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi nạp code: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void webViewBlockly_Click(object sender, EventArgs e)
        {

        }
    }
}