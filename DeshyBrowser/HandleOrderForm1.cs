using DBService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DeshyBrowser
{
    public partial class HandleOrderForm1 : Form
    {

        DBConnect connection = DBConnect.Instance;
        public static string strSQL = "";
        public HandleOrderForm1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 取得每一行
            string[] lines = txtordernoList.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            // 用 StringBuilder 組合結果
            StringBuilder sb = new StringBuilder();
            List<string> shortLines = new List<string>();
            listBox1.Items.Clear();
            foreach (string line in lines)
            {
                // 取前 19 個字元（如果不滿 19，就取全部）
                string shortLine = line.Length >= 19 ? line.Substring(0, 19) : line;
                sb.AppendLine(shortLine);
                listBox1.Items.Add(shortLine);
                shortLines.Add(shortLine);
            }

            // 重新把結果放回 TextBox
            txtordernoList.Text = sb.ToString();
            label1.Text = "筆數:" + listBox1.Items.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var selectedTexts = listBox1.SelectedItems
                                .Cast<object>()
                                .Select(x => x?.ToString() ?? "")
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .ToList();

            // 程式所在目錄（也可用 Application.StartupPath）
            string folder = Application.StartupPath;
            string path = Path.Combine(@"c:\bk", "orders.txt");

            try
            {
                // 覆蓋寫入（每個元素一行）
                File.WriteAllLines(path, selectedTexts, new UTF8Encoding(false));

                // 若要改為「追加」而不是覆蓋：
                // File.AppendAllLines(path, selectedTexts, new UTF8Encoding(false));

                MessageBox.Show($"已寫入 {selectedTexts.Count} 行至：\n{path}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("寫入失敗：" + ex.Message);
            }
        }

        private void HandleOrderForm1_Load(object sender, EventArgs e)
        {

            label2.Text = MainForm.gotime;
            return;
            string path = Path.Combine(Application.StartupPath, "gotime.txt"); // 與程式同目錄
            try
            {
                if (!File.Exists(path)) { label2.Text = "(gotime.txt 不存在)"; return; }

                // 允許其他程式同時寫入時也能讀（避免檔案被鎖）
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs, Encoding.UTF8, true)) // UTF-8，自動偵測 BOM
                {
                    var text = sr.ReadToEnd();
                    label2.Text = text.Trim();        // 去除首尾空白/換行
                }
            }
            catch (Exception ex)
            {
                label2.Text = "讀取失敗：" + ex.Message;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                string text = Convert.ToString(listBox1.Items[i]) ?? string.Empty;
                int take = Math.Min(19, text.Length);
                sb.Append(text.AsSpan(0, take));
                if (i < listBox1.Items.Count - 1) sb.AppendLine(); // 或 sb.Append(" | ");
            }
            string body = sb.ToString();


            strSQL = $"update orders_config set t1data='{body}' where t1group='orders' and t1='ordernos';";

            try
            {
                connection.ExecuteNoQuery(strSQL);
                MessageBox.Show("update ok");
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string url = "http://192.168.2.55:8070/orders-config";
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true   // 很重要：讓系統用預設瀏覽器開啟
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法開啟網址：\n" + ex.Message);
            }
        }
    }
}
