using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DBService;
using System.Collections;
using System.Diagnostics;
using System.IO;

namespace DeshyBrowser
{
    public partial class MainForm : Form
    {

        DBConnect connection = DBConnect.Instance;
        public string strSQL = "";
        private DeshyBrowser.TimerClass1 Vcodetimer;
        public static int openCount = 0;
        public static string mydevicename = "";
        private NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();

        public static string gotime = "";

        public static ArrayList arrOrders = new ArrayList();
        public static ArrayList arrOrders6 = new ArrayList();

        public static string myNAME = "";
        public static string myPASSWORD = "";

        public static bool isclicked = false;

        public static bool isorderfile = false;

        public MainForm()
        {
            InitializeComponent();
            openCount = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 主螢幕可用區域（已排除工作列）
            var wa = Screen.PrimaryScreen.WorkingArea;

            int cols = 3, rows = 2;
            int gap = 8; // 每格留點間距（可改）
            int cellW = wa.Width / cols;
            int cellH = wa.Height / rows;

            // 自動產生 4*3 = 12 個位置
            List<Point> slots = new List<Point>();
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    slots.Add(new Point(wa.Left + c * cellW, wa.Top + r * cellH));
                }
            }

            // slots 裡現在有 12 個位置

            for (int i = 0; i < slots.Count; i++)
            {
                var f = new BrowserForm(openCount + 1)   // ← 把「第幾個」傳進去（1-based）
                {
                    StartPosition = FormStartPosition.Manual
                };
                openCount++;
                var loc = new Point(slots[i].X + gap / 2, slots[i].Y + gap / 2);
                var size = new Size(Math.Max(200, cellW - gap), Math.Max(150, cellH - gap));

                f.Bounds = new Rectangle(loc, size);
                f.Show();
            }
        }

        private void bnCloseAllBrowser_Click(object sender, EventArgs e)
        {
            // 先複製成清單避免迭代時集合變動
            var targets = Application.OpenForms.OfType<BrowserForm>().ToList();
            foreach (var f in targets)
                f.Close();        // 觸發各自的 FormClosing/Disposed


            this.Close();
        }

        private void MainForm_Click(object sender, EventArgs e)
        {

        }


        private bool t1()
        {

            string path = Path.Combine(@"c:\bk", "gotime.txt"); // 與程式同目錄
            try
            {
                if (!File.Exists(path)) { lbgotime.Text = "(gotime.txt 不存在)"; return false; }

                // 允許其他程式同時寫入時也能讀（避免檔案被鎖）
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs, Encoding.UTF8, true)) // UTF-8，自動偵測 BOM
                {
                    var text = sr.ReadToEnd();
                    lbgotime.Text = text.Trim();        // 去除首尾空白/換行
                    gotime = text.Trim();
                }
                return true;
            }
            catch (Exception ex)
            {
                lbgotime.Text = "讀取失敗：" + ex.Message;
                return false;
            }
        }

        private string read_device()
        {
            string devicename = "";
            string path = @"C:\bk\device.txt";
            if (File.Exists(path))
            {
                List<string> lines = new List<string>(File.ReadAllLines(path));
                foreach (var line in lines)
                {
                    Console.WriteLine(line);
                    devicename = line;
                }
            }
            else
            {
                Console.WriteLine("找不到檔案！");
                devicename = "";
            }
            return devicename;
        }

        private void readfileaccount()
        {
            string path = @"c:\bk\account.txt"; // 或完整路徑，例如 @"C:\path\to\account.txt"

            try
            {
                var lines = File.ReadAllLines(path);

                if (lines.Length < 2)
                {
                    Console.WriteLine("account.txt 內容不完整（需要至少 2 行）");
                    return;
                }

                string id = lines[0].Trim();
                string password = lines[1].Trim();
                lbID.Text = id;
                lbPWD.Text = password;
                myNAME = id;
                myPASSWORD = password;
                Console.WriteLine($"ID: {id}");
                Console.WriteLine($"Password: {new string('*', Math.Min(8, password.Length))} (masked)");
                // 切勿在生產環境直接把密碼寫到 log
            }
            catch (Exception ex)
            {
                Console.WriteLine($"讀檔錯誤: {ex.Message}");
            }

        }


        private string get_godateformdeviceno(string deviceno)
        {
            string a = "";
            string strSQL = $"select t1,t1data from orders_config where t1='{deviceno}' and t1group='senddate';";
            DataTable dt = connection.GetDataTableFromSQL(strSQL);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    a = dt.Rows[0]["t1data"].ToString();


                }

            }

            lbgotime.Text = a;
            return a;

        }

        private string get_orders()
        {
            string a = "";
            string strSQL = $"select t1,t1data from orders_config where t1='ordernos' and t1group='orders';";
            DataTable dt = connection.GetDataTableFromSQL(strSQL);
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    a = dt.Rows[0]["t1data"].ToString();


                }

            }

            lborders.Text = a;

            return a;

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            mydevicename = read_device();
            lbdevicename.Text = lbdevicename.Text + " " + mydevicename;

            readfileaccount(); //讀取帳密
            addc_bk_dir();

            gotime = get_godateformdeviceno(mydevicename);
            if (File.Exists(@"c:\bk\gotime.txt"))
            {
                gotime = readgotime();
            }

            if (isorderfile == true)
            {
                GetOrderByFile();
            }
            else
            {
                string orders = get_orders();
                arrOrders.Clear();
                if (orders != null)
                {
                    var ids = (orders ?? "")
                            .Split(new[] { '\r', '\n', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (ids.Length > 0)
                    {
                        for (int i = 0; i < ids.Length; i++)
                        {
                            arrOrders.Add(ids[i]);
                        }
                    }
                }
            }
            lbcount.Text = $"筆數:{arrOrders.Count}";

            //if (File.Exists(@"c:\bk\orders.txt"))
            //{
            //    bool isgotime = t1();

            //}

            Vcodetimer = new TimerClass1((DateTime.Now + TimeSpan.FromSeconds(3)).TimeOfDay);

            Vcodetimer.Due += () =>
            {

            };
            Vcodetimer.Start();


            button2_Click(sender, EventArgs.Empty);
            cbisclicked_CheckedChanged(sender, EventArgs.Empty);
            cbisorderfile_CheckedChanged(sender, EventArgs.Empty);
        }


        private string readgotime()
        {
            string path = @"c:\bk\gotime.txt";
            
            string firstLine = File.Exists(path) ? File.ReadLines(path).FirstOrDefault() : "";

            return firstLine;
        }

        private void addc_bk_dir()
        {

            try
            {
                string path = @"C:\bk";
                Directory.CreateDirectory(path);
                Console.WriteLine($"OK: {path} 已存在或已建立。");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("權限不足，請以系統管理員身分執行或改用可寫入的路徑。");
            }
            catch (Exception ex)
            {
                Console.WriteLine("建立目錄失敗：" + ex.Message);
            }

        }

        private void txtCount_TextChanged(object sender, EventArgs e)
        {
            if (cbisorderfile.Checked==true)
            {
                return;
            }

            arrOrders6.Clear();
            ArrayList arrOrdersC = (ArrayList)arrOrders.Clone();

            if (arrOrdersC != null && arrOrdersC.Count > 0)
            {
                if (txtCount.Text == "1")
                {
                    if (arrOrdersC.Count < 6)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(0, 6);

                }
                else if (txtCount.Text == "2")
                {
                    if (arrOrdersC.Count < 12)
                        return;

                    arrOrders6 = arrOrdersC.GetRange(6, 6);
                }
                else if (txtCount.Text == "3")
                {
                    if (arrOrdersC.Count < 18)
                        return;

                    arrOrders6 = arrOrdersC.GetRange(12, 6);
                }
                else if (txtCount.Text == "4")
                {
                    if (arrOrdersC.Count < 24)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(18, 6);
                }
                else
                {
                    if (arrOrdersC.Count < 6)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(0, 6);
                }
                // 或逐行印
                for (int i = 0; i < arrOrders6.Count; i++)
                {
                    Debug.Print($"({txtCount.Text}){i + 1}. {arrOrders6[i]}");
                }

                MessageBox.Show("OK");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            arrOrders6.Clear();
            ArrayList arrOrdersC = (ArrayList)arrOrders.Clone();

            if (arrOrdersC != null && arrOrdersC.Count > 0)
            {
                if (txtCount.Text == "1")
                {
                    if (arrOrdersC.Count < 6)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(0, 6);

                }
                else if (txtCount.Text == "2")
                {
                    if (arrOrdersC.Count < 12)
                        return;

                    arrOrders6 = arrOrdersC.GetRange(6, 6);
                }
                else if (txtCount.Text == "3")
                {
                    if (arrOrdersC.Count < 18)
                        return;

                    arrOrders6 = arrOrdersC.GetRange(12, 6);
                }
                else if (txtCount.Text == "4")
                {
                    if (arrOrdersC.Count < 24)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(18, 6);
                }
                else
                {
                    if (arrOrdersC.Count < 6)
                        return;
                    arrOrders6 = arrOrdersC.GetRange(0, 6);
                }
                // 或逐行印
                for (int i = 0; i < arrOrders6.Count; i++)
                {
                    Debug.Print($"({txtCount.Text}){i + 1}. {arrOrders6[i]}");
                }

                MessageBox.Show("OK");
            }
        }

        private void bnOpenOrderManager_Click(object sender, EventArgs e)
        {
            HandleOrderForm1 handleOrderForm1 = new HandleOrderForm1();
            handleOrderForm1.Show();
        }

        private void cbisclicked_CheckedChanged(object sender, EventArgs e)
        {
            if (cbisclicked.Checked)
            {
                isclicked = false;
            }
            else
            {
                isclicked = true;
            }

            Debug.Print(isclicked.ToString());
        }

        private void cbisorderfile_CheckedChanged(object sender, EventArgs e)
        {
            if (cbisorderfile.Checked)
            {
                isorderfile = true;
                if (isorderfile == true)
                {
                    GetOrderByFile();
                    lborders.Text = "";
                }
                else
                {
                    string orders = get_orders();
                    arrOrders.Clear();
                    if (orders != null)
                    {
                        var ids = (orders ?? "")
                                .Split(new[] { '\r', '\n', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (ids.Length > 0)
                        {
                            for (int i = 0; i < ids.Length; i++)
                            {
                                arrOrders.Add(ids[i]);
                            }
                        }
                    }
                }
                lbcount.Text = $"筆數:{arrOrders.Count}";
            }
            else
            {
                isorderfile = false;
                if (isorderfile == true)
                {
                    GetOrderByFile();
                    lborders.Text = "";
                }
                else
                {
                    string orders = get_orders();
                    arrOrders.Clear();
                    if (orders != null)
                    {
                        var ids = (orders ?? "")
                                .Split(new[] { '\r', '\n', '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (ids.Length > 0)
                        {
                            for (int i = 0; i < ids.Length; i++)
                            {
                                arrOrders.Add(ids[i]);
                            }
                        }
                    }
                }
                lbcount.Text = $"筆數:{arrOrders.Count}";
            }

            Debug.Print(isorderfile.ToString());
        }


        private ArrayList GetOrderByFile()
        {

            arrOrders.Clear();
            arrOrders6.Clear();
            string OrdersFilePath = @"c:\bk\orders.txt";
            //if (!File.Exists(OrdersFilePath)) return arrOrders;
            if (cbisorderfile.Checked==false) return arrOrders;
            // 自動偵測 BOM；支援 UTF-8/UTF-16 等
            using (var fs = File.OpenRead(OrdersFilePath))
            using (var sr = new StreamReader(fs, detectEncodingFromByteOrderMarks: true))
            {
                var list = new System.Collections.Generic.List<string>();
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    line = line.Trim();

                    // 去掉註解與空行（支援 # 與 //）
                    if (line.StartsWith("#")) continue;
                    var p = line.IndexOf("//", StringComparison.Ordinal);
                    if (p >= 0) line = line.Substring(0, p).Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    list.Add(line);
                    arrOrders.Add(line);
                    arrOrders6.Add(line);
                }

                
                
            }

            return arrOrders;
        }
    }
}
