using DeshyBrowser;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Wpf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;
//using static Google.Protobuf.Collections.MapField<TKey, TValue>;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using Button = System.Windows.Forms.Button;
using TextBox = System.Windows.Forms.TextBox;
using WebView2 = Microsoft.Web.WebView2.WinForms.WebView2;

namespace DeshyBrowser
{
    public partial class BrowserForm : Form
    {
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool SetCursorPos(int X, int Y);

        static readonly object _clipLock = new object();

        //public int Timeleft = 10;
        public int Timeleft { get; set; } = Random.Shared.Next(8, 13); // 8~12

        // 拖曳狀態
        bool _dragging = false;
        Point _dragOffset;
        bool _vdragging = false;
        Point _vdragOffset;

        private string _profileId;
        private NLog.Logger _logger = NLog.LogManager.GetCurrentClassLogger();
        private string _cachedBtnToken;
        public bool ok1 = false;
        public bool ok2 = false;
        public bool ok3 = false;
        private DeshyBrowser.TimerClass1 Vcodetimer;
        private DeshyBrowser.TimerClass1 Sendtimer;
        private readonly int? _initialIndex;   // 想傳進來的數字（例如第幾筆單號）
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private TextBox urlBox;
        private Button goBtn;
        private int bNO;
        private TextBox tbNavigate;   // ← 加這行（變成欄位）
        private TextBox stateinfo;
        private Button btnok1;
        private Button btnok2;
        private Button btnok3;

        private TextBox txtX;
        private TextBox txtY;
        private Button bnXYCheck;

        private TextBox txtvX;
        private TextBox txtvY;
        private Button bnvXYCheck;

        private Panel showpanel;
        private Panel showvpanel;

        // 中央 WebView 容器
        private Panel webHost;

        // 右側固定寬度的側邊欄
        private Panel sidePanel;

        

        private int tCount = 0;

        // 側欄展開/收合狀態
        private const float SideExpandedCm = 5f;
        private const float SideCollapsedCm = 1f;
        private bool _sideCollapsed = false;

        private static int mydevice_w;

        public static string orderno = "E56B211911406050899";
        private readonly string OrdersFilePath = Path.Combine(@"c:\bk", "orders.txt");

        private int xcode;
        private int ycode;
        private int vxcode;
        private int vycode;
        private bool _captchaHelperInstalled;
        private bool _captchaHandlerRegistered;

        public BrowserForm(int index, string profileId = null)  // 多載：可帶數字進來
        {
            InitializeComponent();
            _initialIndex = index;
            _profileId = profileId ?? $"User_{index}";
            Debug.WriteLine(_profileId);

            this.Text = "德興瀏覽器";

            var screen = Screen.PrimaryScreen.Bounds;
            this.Width = screen.Width / 3;
            mydevice_w = screen.Width;
            this.Height = screen.Height / 2;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.AutoScaleMode = AutoScaleMode.Dpi;

            urlBox = new TextBox { Dock = DockStyle.Top, Height = 30 };
            goBtn = new Button { Text = "Go", Dock = DockStyle.Top, Height = 30 };

            // 中央 WebHost
            webHost = new Panel { Dock = DockStyle.Fill };
            webView = new WebView2 { Dock = DockStyle.Fill };
            // ★ 指定個別設定檔
            //string RprofileId = $"DS{DateTime.Now:yyyyMMddHHmmss}_{RandomCode(5)}";
            string RprofileId2 = $"DS{index}";

            webView.CreationProperties = new Microsoft.Web.WebView2.WinForms.CoreWebView2CreationProperties
            {
                // ★ 這裡決定 profileId：yyyyMMddHHmmss_ABCDE

                UserDataFolder = GetProfilePath(RprofileId2),

            };

            webHost.Controls.Add(webView);

            // 右側側欄（預設 5 cm）
            sidePanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = CmToPx(SideExpandedCm),
                Padding = new Padding(8),
                //Cursor = Cursors.SizeWE
            };

            // 在側欄放一些範例控制項
            var lbl = new Label { Text = "快捷工具", AutoSize = true };
            var btnCopyMgr = new Button { Text = "管編", Width = 60, Top = 30 };
            var btnCopyAcc = new Button { Text = "帳號", Width = 60, Top = 60 };
            var btnCopyPwd = new Button { Text = "密碼", Width = 60, Top = 90 };
            btnok1 = new Button { Text = "ok1", Width = 60, Top = 30 };
            btnok2 = new Button { Text = "ok2", Width = 60, Top = 60 };
            btnok3 = new Button { Text = "ok3", Width = 60, Top = 90 };
            stateinfo = new TextBox { Width = 200, Top = 160, PlaceholderText = "提示進度條" };
            tbNavigate = new TextBox { Width = 180, Top = 120, PlaceholderText = "輸入網址後 Enter" };
            txtX = new TextBox { Width = 60, Top = 210, Left = 35, PlaceholderText = "x座標" };
            txtY = new TextBox { Width = 60, Top = 210, Left = 100, PlaceholderText = "y座標" };
            bnXYCheck = new Button { Text = "C", Width = 20, Top = 210, Left = 0 };

            txtvX = new TextBox { Width = 60, Top = 240, Left = 35, PlaceholderText = "vx座標" };
            txtvY = new TextBox { Width = 60, Top = 240, Left = 100, PlaceholderText = "vy座標" };
            bnvXYCheck = new Button { Text = "V", Width = 20, Top = 240, Left = 0 };
            showpanel = new Panel { BackColor = Color.Green, Width = 20, Height = 20, Top = 10, Left = 10 };
            showvpanel = new Panel { BackColor = Color.Red, Width = 20, Height = 20, Top = 10, Left = 50 };
            
            btnok1.Left = btnok2.Left = btnok3.Left = 8 + 65;
            btnCopyMgr.Left = btnCopyAcc.Left = btnCopyPwd.Left = tbNavigate.Left = 8;
            lbl.Left = 8;

            btnCopyMgr.Click += (_, __) => SetClipboardTextSafe("E56B2119");
            btnCopyAcc.Click += (_, __) => SetClipboardTextSafe("cc651227p2");
            btnCopyPwd.Click += (_, __) => SetClipboardTextSafe("@Abc123@");

            btnok1.Click += btnok1_Click;
            btnok2.Click += btnok2_Click;
            btnok3.Click += btnok3_Click;

            bnXYCheck.Click += bnXYCheck_Click;
            bnvXYCheck.Click += bnvXYCheck_Click;
            //this.KeyDown += (s, e) =>
            //{

            //};
            tbNavigate.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(tbNavigate.Text))
                {
                    if (TryGetLeadingIndex(tbNavigate.Text, out int idx))
                    {
                        var order = GetOrderByIndex(idx, out int total);
                        if (order != null)
                        {
                            tbNavigate.Text = order;          // 回填單號
                            SetClipboardTextSafe(order);         // 也順便複製到剪貼簿（可留可刪）
                                                                 // 如果要連動你前面做的填欄/查詢，這裡可以呼叫：
                                                                 // await FillEntryAndQueryAsync(order, runQuery: true);
                        }
                        else
                        {
                            MessageBox.Show(total == 0
                                ? "orders.txt 沒有任何單號。"
                                : $"超出範圍：共有 {total} 筆，沒有第 {idx} 筆。");
                        }
                        //e.SuppressKeyPress = true; // 避免 Enter 叮聲
                        //e.Handled = true;
                    }
                    // 若不是數字開頭，就不處理，保留原本內容
                }
            };


            // 加進 Panel
            sidePanel.Controls.Add(lbl);
            sidePanel.Controls.Add(btnCopyMgr);
            sidePanel.Controls.Add(btnCopyAcc);
            sidePanel.Controls.Add(btnCopyPwd);
            sidePanel.Controls.Add(btnok1);
            sidePanel.Controls.Add(btnok2);
            sidePanel.Controls.Add(btnok3);
            sidePanel.Controls.Add(tbNavigate);
            sidePanel.Controls.Add(stateinfo);
            sidePanel.Controls.Add(txtX);
            sidePanel.Controls.Add(txtY);
            sidePanel.Controls.Add(bnXYCheck);
            sidePanel.Controls.Add(txtvX);
            sidePanel.Controls.Add(txtvY);
            sidePanel.Controls.Add(bnvXYCheck);
            this.Controls.Add(showpanel);
            this.Controls.Add(showvpanel);
            
            showpanel.BringToFront();
            showvpanel.BringToFront();
            panelforTimer.BringToFront();



            // 事件掛上
            showpanel.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _dragging = true;
                _dragOffset = e.Location;   // 滑鼠在 panel 內的相對點
                showpanel.Capture = true;
                showpanel.BringToFront();
            };
            showvpanel.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _vdragging = true;
                _vdragOffset = e.Location;   // 滑鼠在 panel 內的相對點
                showvpanel.Capture = true;
                showvpanel.BringToFront();
            };
            showpanel.MouseMove += (s, e) =>
            {
                if (!_dragging) return;
                // 以父容器為座標系
                var parent = showpanel.Parent;
                var pt = parent.PointToClient(Cursor.Position);
                pt.Offset(-_dragOffset.X, -_dragOffset.Y);

                // (可選) 夾在父容器範圍內，避免跑出邊界
                pt.X = Math.Max(0, Math.Min(pt.X, parent.ClientSize.Width - showpanel.Width));
                pt.Y = Math.Max(0, Math.Min(pt.Y, parent.ClientSize.Height - showpanel.Height));

                showpanel.Location = pt;
            };
            showvpanel.MouseMove += (s, e) =>
            {
                if (!_vdragging) return;
                // 以父容器為座標系
                var parent = showvpanel.Parent;
                var pt = parent.PointToClient(Cursor.Position);
                pt.Offset(-_vdragOffset.X, -_vdragOffset.Y);

                // (可選) 夾在父容器範圍內，避免跑出邊界
                pt.X = Math.Max(0, Math.Min(pt.X, parent.ClientSize.Width - showvpanel.Width));
                pt.Y = Math.Max(0, Math.Min(pt.Y, parent.ClientSize.Height - showvpanel.Height));

                showvpanel.Location = pt;
            };
            showpanel.MouseUp += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _dragging = false;
                showpanel.Capture = false;
                ShowCenterBadge(showpanel);               // 顯示父容器座標
                                                          // 或
                                                          //ShowCenterBadge(showpanel, true);        // 顯示螢幕座標
                                                          //ShowOkBadge(showpanel);   // 放開後顯示 OK
            };
            showvpanel.MouseUp += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _vdragging = false;
                showvpanel.Capture = false;
                ShowvCenterBadge(showvpanel);               // 顯示父容器座標
                                                            // 或
                                                            //ShowCenterBadge(showpanel, true);        // 顯示螢幕座標
                                                            //ShowOkBadge(showpanel);   // 放開後顯示 OK
            };
            // 右側欄雙擊可收合/展開
            //sidePanel.DoubleClick += (_, __) => ToggleSidePanel();
            //lbl.DoubleClick += (_, __) => ToggleSidePanel();
            //btnCopyMgr.DoubleClick += (_, __) => ToggleSidePanel();
            //btnCopyAcc.DoubleClick += (_, __) => ToggleSidePanel();
            //btnCopyPwd.DoubleClick += (_, __) => ToggleSidePanel();
            //tbNavigate.DoubleClick += (_, __) => ToggleSidePanel();

            // 加入到 Form
            this.Controls.Add(webHost);
            this.Controls.Add(sidePanel);
            this.Controls.Add(goBtn);
            this.Controls.Add(urlBox);

            goBtn.Click += GoBtn_Click;
            this.Load += BrowserForm_Load;

            // DPI / 尺寸改變時，重算側欄寬度
            //this.Resize += (_, __) => ApplySideWidth();
            //this.DpiChanged += (_, __) => ApplySideWidth();

            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {


                if (e.Alt && e.KeyCode == System.Windows.Forms.Keys.Q)
                {
                    string gx = System.Windows.Forms.Cursor.Position.X.ToString();
                    string gy = System.Windows.Forms.Cursor.Position.Y.ToString();
                    Debug.WriteLine($"(x,y)=({gx},{gy})");
                    xcode = Convert.ToInt32(gx);
                    ycode = Convert.ToInt32(gy);
                    txtX.Text = xcode.ToString();
                    txtY.Text = ycode.ToString();
                    txtX.BackColor = Color.LightGray;
                    txtY.BackColor = Color.LightGray;

                }


                //if (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add)
                //{
                //    webView.ZoomFactor = Math.Min(3.0, webView.ZoomFactor + 0.1);
                //    e.Handled = true;
                //}
                //else if (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract)
                //{
                //    webView.ZoomFactor = Math.Max(0.25, webView.ZoomFactor - 0.1);
                //    e.Handled = true;
                //}
                //else if (e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0)
                //{
                //    webView.ZoomFactor = 1.0; // 重置為 100%
                //    e.Handled = true;
                //}
            };

            showpanel.ContextMenuStrip = contextMenuStrippanel;
            showvpanel.ContextMenuStrip = contextMenuStripvpanel;
            txtY.ContextMenuStrip = contextMenuStripSend;
            txtX.ContextMenuStrip = contextMenuStripSend;
            txtvY.ContextMenuStrip = contextMenuStripvSend;
            txtvX.ContextMenuStrip = contextMenuStripvSend;
        }


        private static string GetProfilePath(string profileId)
        {
            var baseDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DeshyBrowser", "WebView2Profiles");
            Directory.CreateDirectory(baseDir);
            return Path.Combine(baseDir, Sanitize(profileId));
        }
        private static string Sanitize(string s)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                s = s.Replace(c, '_');
            return s;
        }



        private async void BrowserForm_Load(object sender, EventArgs e)
        {
            urlBox.Text = "https://wmc.kcg.gov.tw/Home/Login";

            // 若有帶數字，這裡就使用它（以下只是範例，你可改成自己的需求）
            if (_initialIndex.HasValue)
            {
                // 例：把「第 index 筆單號」讀出來，填到 tbNavigate 並可接著查詢
                //var order = GetOrderByIndex(_initialIndex.Value, out _); // 你先前寫好的方法
                if (!string.IsNullOrEmpty(_initialIndex.ToString()))
                {
                    tbNavigate.Text = _initialIndex.ToString();             // 顯示
                                                                            //Clipboard.SetText(order);            // 需要的話
                                                                            // 直接查詢（或改成 false 只填不查）
                                                                            //await FillEntryAndQueryAsync(order, runQuery: true);
                }

                // 也可以順便在標題顯示第幾格
                this.Text = $"德興瀏覽器 - #{_initialIndex.Value}";


                //auto open go
                int t = Convert.ToInt32(_initialIndex);
                //int gaptime = (t - 1) * 2000;
                var rnd = new Random();
                int gaptime = rnd.Next(5, 21) * 100;  // 範圍：500, 600, ..., 2000
                await Task.Delay(gaptime);
                //System.Threading.Thread.Sleep(gaptime);
                GoBtn_Click(sender, EventArgs.Empty);

                string path = @"C:\bk";
                if (Directory.Exists(path))
                {
                    string fn = _initialIndex.ToString() + ".txt";
                    //string path = @"C:\bk";
                    ;
                    //return Path.Combine(path, fileName);
                    if (File.Exists(Path.Combine(path, fn)))
                    {
                        LoadXYFromFile();
                    }
                    string vfn = "v" + _initialIndex.ToString() + ".txt";
                    //string path = @"C:\bk";
                    ;
                    //return Path.Combine(path, fileName);
                    if (File.Exists(Path.Combine(path, vfn)))
                    {
                        LoadvXYFromFile();
                    }
                }

            }

            await webView.EnsureCoreWebView2Async();
            // 關閉內建縮放快捷鍵（可選）
            webView.CoreWebView2.Settings.IsZoomControlEnabled = false;

            //webView.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = true;

            //webView.CoreWebView2.AcceleratorKeyPressed += (s, e) =>
            //{
            //    if (e.KeyEventKind != CoreWebView2KeyEventKind.KeyDown) return;
            //    // Alt 是否按下
            //    bool altDown = (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
            //    if (altDown && e.VirtualKey == (int)Keys.Q)
            //    {
            //        e.Handled = true;
            //        BeginInvoke(new Action(DoAltQ));
            //    }
            //};


            // 設定縮放比例為 75%
            if (mydevice_w <= 1400)
                webView.ZoomFactor = 0.5;
            else
                webView.ZoomFactor = 0.75;
            //webView.Source = new Uri("https://wmc.kcg.gov.tw/Home/Login");

            await InstallCaptchaHelperAsync();
            RegisterCaptchaMessageHandler(); // 只註冊一次 WebMessageReceived


            bNO = Convert.ToInt32(tbNavigate.Text);

        }

        private void btnok1_Click(object sender, EventArgs e)
        {
            ok1 = true;
            btnok1.BackColor = Color.Green;

        }
        private void btnok2_Click(object sender, EventArgs e)
        {
            ok2 = true;
            btnok2.BackColor = Color.Green;
        }
        private void btnok3_Click(object sender, EventArgs e)
        {
            ok3 = true;
            btnok3.BackColor = Color.Green;
        }
        private void bnXYCheck_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtX.Text, out int cx) || !int.TryParse(txtY.Text, out int cy))
            {
                MessageBox.Show("請輸入正確的整數 X / Y");
                return;
            }
            //await Task.Delay(5000);
            int left = cx - showpanel.Width / 2;
            int top = cy - showpanel.Height / 2;
            showpanel.Location = new Point(left, top);

            // 1) 在父容器的客戶座標 (cx,cy) 直接點一下
            //showpanel.Visible = false;
            //var basis = showpanel.Parent ?? this;   // 若無父容器就用表單本身
            //MouseClicker.ClickAtClient(basis, cx, cy);

        }
        private void bnvXYCheck_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtvX.Text, out int cx) || !int.TryParse(txtvY.Text, out int cy))
            {
                MessageBox.Show("請輸入正確的整數 X / Y");
                return;
            }
            //await Task.Delay(5000);
            int left = cx - showvpanel.Width / 2;
            int top = cy - showvpanel.Height / 2;
            showvpanel.Location = new Point(left, top);

            // 1) 在父容器的客戶座標 (cx,cy) 直接點一下
            //showpanel.Visible = false;
            //var basis = showpanel.Parent ?? this;   // 若無父容器就用表單本身
            //MouseClicker.ClickAtClient(basis, cx, cy);

        }
        private async void GoBtn_Click(object sender, EventArgs e)
        {
            btnok1.BackColor = Color.Empty;
            btnok2.BackColor = Color.Empty;
            btnok3.BackColor = Color.Empty;

            // 確保 CoreWebView2 已初始化
            await webView.EnsureCoreWebView2Async();

            // 1) 開啟目標頁並捲動（先到底再往上）
            await Task.Delay(5000);
            await NavigateAndScrollAsync(urlBox.Text);
            //await Task.Delay(5000);
            // 如果你仍要去 Google 再回來，可以取消註解這段：
            //await NavigateAndScrollAsync("https://www.google.com.tw", scrollAfterNav: false);
            //await Task.Delay(3000);
            //await NavigateAndScrollAsync(urlBox.Text);
            //await Task.Delay(3000);
            string udf = webView.CoreWebView2.Environment.UserDataFolder;
            Debug.Print("UserDataFolder = " + udf);
        }

        /// <summary>
        /// 導航到指定網址並（可選）在完成後做「到底->回捲」
        /// </summary>
        private readonly TimeSpan _minGap = TimeSpan.FromSeconds(1.2);
        private DateTime _lastNavAt = DateTime.MinValue;
        private int _backoffStep = 0;
        public async Task NavigateSmartAsync(string url)
        {
            // simple pacing between navigations
            var gap = DateTime.UtcNow - _lastNavAt;
            if (gap < _minGap)
                await Task.Delay(_minGap - gap);

            var tcs = new TaskCompletionSource<bool>();
            void Handler(object? sender, CoreWebView2NavigationCompletedEventArgs args)
            {
                webView.CoreWebView2.NavigationCompleted -= Handler;
                if (args.IsSuccess)
                {
                    _backoffStep = 0; // success resets backoff
                    tcs.TrySetResult(true);
                }
                else
                {
                    // Not all failures are 429; WebResourceResponseReceived handler does deeper detection
                    tcs.TrySetResult(false);
                }
            }

            webView.CoreWebView2.NavigationCompleted += Handler;
            _lastNavAt = DateTime.UtcNow;
            webView.CoreWebView2.Navigate(url);

            await tcs.Task;
        }
        private async Task NavigateAndScrollAsync(string url, bool scrollAfterNav = true)
        {
            var tcs = new TaskCompletionSource<bool>();
            EventHandler<CoreWebView2NavigationCompletedEventArgs> handler = null;
            handler = (s, e) =>
            {
                webView.CoreWebView2.NavigationCompleted -= handler;
                tcs.TrySetResult(true);
            };
            webView.CoreWebView2.NavigationCompleted += handler;

            //webView.CoreWebView2.Navigate(url);
            await NavigateSmartAsync(url);  // your target
            await tcs.Task;

            webView.CoreWebView2.Settings.IsScriptEnabled = true;

            await webView.EnsureCoreWebView2Async();
            await webView.CoreWebView2.ExecuteScriptAsync("document.body.style.outline='3px solid red'");



            if (scrollAfterNav)
            {
                await ScrollToBottomAsync();        // 你的智慧捲底
                await Task.Delay(300);              // 讓底部內容稳定一下（可調）
                await ScrollUpSlightlyAsync(80, 0.52); // 至少 80px，或視窗高度 22%
            }
            //await ScrollToBottomAsync(); 
        }


        private async Task ScrollToBottomAsync(int pauseMs = 250)
        {
            await webView.EnsureCoreWebView2Async();

            string js = @"
(function(){
  // 先試頂層
  var root = document.scrollingElement || document.documentElement || document.body;
  root.scrollTop = root.scrollHeight;

  // 尋找頁面中『可垂直滾動』且『可滾距離最大』的元素
  var nodes = document.querySelectorAll('*');
  var best = null, bestScore = 0;
  for (var i=0;i<nodes.length;i++){
    var el = nodes[i];
    var cs = getComputedStyle(el);
    if (!(/auto|scroll/i.test(cs.overflowY))) continue;
    var canScroll = el.scrollHeight > el.clientHeight + 2;
    if (!canScroll) continue;
    var score = el.scrollHeight - el.clientHeight;
    if (score > bestScore) { best = el; bestScore = score; }
  }
  if (best) best.scrollTop = best.scrollHeight;

  // 回傳一些資訊（JSON 字串），僅供除錯用
  return JSON.stringify({
    root: {top: root.scrollTop, h: root.scrollHeight, vh: window.innerHeight},
    innerUsed: !!best
  });
})();";
            var _ = await webView.CoreWebView2.ExecuteScriptAsync(js);
            await Task.Delay(pauseMs);
        }




        private async Task ScrollUpSlightlyAsync(int minPixels = 80, double viewportRatio = 0.18, bool smooth = true)
        {
            await webView.EnsureCoreWebView2Async();

            string js = @"
(function(minPx, ratio, smooth){
  var root = document.scrollingElement || document.documentElement || document.body;

  // 找出頁面中『可垂直滾動』且『可滾距離最大』的元素
  function findBestScrollable(){
    var nodes = document.querySelectorAll('*');
    var best = null, bestScore = 0;
    for (var i=0;i<nodes.length;i++){
      var el = nodes[i], cs = getComputedStyle(el);
      if (!(/auto|scroll/i.test(cs.overflowY))) continue;
      var canScroll = el.scrollHeight > el.clientHeight + 2;
      if (!canScroll) continue;
      var score = el.scrollHeight - el.clientHeight;
      if (score > bestScore) { best = el; bestScore = score; }
    }
    return best;
  }

  var best = findBestScrollable();
  var target = best || root;

  // 依視窗高度計算回捲量，至少 minPx
  var delta = Math.max(minPx, Math.floor(window.innerHeight * ratio));

  target.scrollBy({ top: -delta, left: 0, behavior: smooth ? 'smooth' : 'auto' });

  return JSON.stringify({ target: best ? 'inner' : 'root', delta: delta, top: target.scrollTop });
})("
        + minPixels + ","
        + viewportRatio.ToString(CultureInfo.InvariantCulture) + ","
        + (smooth ? "true" : "false") + ");";

            _ = await webView.CoreWebView2.ExecuteScriptAsync(js);
        }


        //填入帳密用
        private async Task FillSpecificAsync(string managerCode, string account, string password, bool highlight = true)
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Settings.IsScriptEnabled = true;

            // 遞迴在主文件 + 同源 iframe 內嘗試填入 UnitCode / AccountId / Worpas
            string js = @"
(function(u,a,p,h){
  function setVal(el, val){
    if(!el || val==null) return false;
    try{
      el.focus();
      el.value = val;
      el.dispatchEvent(new Event('input', {bubbles:true}));
      el.dispatchEvent(new Event('change', {bubbles:true}));
      el.blur();
      if(h){
        var old = el.style.outline; el.style.outline='2px solid #22c55e';
        setTimeout(function(){ el.style.outline = old; }, 900);
      }
      return true;
    }catch(e){ return false; }
  }
  function pick(doc, id, name){
    return doc.getElementById(id) || doc.querySelector('[name=""'+name+'""]');
  }
  function fillIn(win){
    try{
      var doc = win.document;
      var ok1 = setVal(pick(doc, 'UnitCode',  'UnitCode'),  u);
      var ok2 = setVal(pick(doc, 'AccountId', 'AccountId'), a);
      var ok3 = setVal(pick(doc, 'Worpas',   'Worpas'),    p);
      var ifs = doc.querySelectorAll('iframe');
      for(var i=0;i<ifs.length;i++){
        try{ fillIn(ifs[i].contentWindow); }catch(e){} // 跨網域自動忽略
      }
      return ok1 || ok2 || ok3;
    }catch(e){ return false; }
  }
  return fillIn(window);
})(" + JsStr(managerCode) + "," + JsStr(account) + "," + JsStr(password) + "," + (highlight ? "true" : "false") + @");";

            await webView.CoreWebView2.ExecuteScriptAsync(js);
        }

        // 安全把 C# 字串變成 JS 字串
        private static string JsStr(string s)
        {
            if (s == null) return "null";
            var sb = new StringBuilder("\"");
            foreach (var ch in s)
            {
                switch (ch)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '\"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(ch); break;
                }
            }
            sb.Append("\"");
            return sb.ToString();
        }

        //填入帳密用test end


        //進場確認單




        //進場確認單
        /// <summary>
        /// 公分轉像素
        /// </summary>
        private int CmToPx(float cm)
        {
            float dpiX = this.DeviceDpi > 0 ? this.DeviceDpi : 96f;
            return (int)Math.Round(dpiX * (cm / 2.54f));
        }

        private void ToggleSidePanel()
        {
            //_sideCollapsed = !_sideCollapsed;
            //ApplySideWidth();
        }

        private void ApplySideWidth()
        {
            int target = CmToPx(_sideCollapsed ? SideCollapsedCm : SideExpandedCm);

            sidePanel.SuspendLayout();
            sidePanel.Width = target;
            sidePanel.ResumeLayout();

            // 收合時隱藏控制項，展開時再顯示
            bool show = !_sideCollapsed;
            foreach (Control ctl in sidePanel.Controls)
                ctl.Visible = show;
        }

        // 你原本的選單複製事件可以保留
        private void 管編ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string code = "E56B2119";
            SetClipboardTextSafe(code);
        }

        private void 帳號ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string code = MainForm.myNAME;
            SetClipboardTextSafe(code);
        }

        private void 密碼ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string code = "@Abc123@";
            SetClipboardTextSafe(code);
        }

        private void 輸入單號ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //string code = "E56B211911406050899";
            //Clipboard.SetText(code);
            //tbNavigate.Text = code;
            // 通用（建議）
            string dir = AppDomain.CurrentDomain.BaseDirectory;

            // WinForms 也可用
            // string dir = Application.StartupPath;

            // .NET Core/5+ 也可用
            // string dir = AppContext.BaseDirectory;
            Process.Start("explorer.exe", dir);
        }

        private async void 自動填入ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //await FillSpecificAsync("E56B2119", "cc651227p2", "@Abc123@", highlight: true);
            await FillSpecificAsync("E56B2119", MainForm.myNAME, MainForm.myPASSWORD, highlight: true);
        }


        private async Task OpenInIframeAsync(string path, string iframeId)
        {
            await webView.EnsureCoreWebView2Async();

            string js = @"
(function(path, iframeId){
  // 1) 先試著直接呼叫 openNaviToIframe（主窗或同源子窗）
  function callIfExists(win){
    try{
      if (typeof win.openNaviToIframe === 'function'){
        win.openNaviToIframe(path, iframeId);
        return true;
      }
    }catch(e){}
    return false;
  }
  if (callIfExists(window)) return 'called_on_window';
  try{
    for (var i=0;i<window.frames.length;i++){
      if (callIfExists(window.frames[i])) return 'called_on_frame';
    }
  }catch(e){}

  // 2) 找到對應 iframe（比對 id / name / data-id），找不到就往子文件遞迴
  function findIframe(doc){
    var list = doc.getElementsByTagName('iframe');
    for (var i=0;i<list.length;i++){
      var el = list[i];
      var id = el.getAttribute('id') || '';
      var nm = el.getAttribute('name') || '';
      var did = el.getAttribute('data-id') || '';
      if (id === iframeId || nm === iframeId || did === iframeId) return el;
    }
    return null;
  }

  var target = findIframe(document);
  if (!target){
    var q = [document], guard = 0;
    while(q.length && guard++ < 20){
      var d = q.shift();
      var ifs = d.getElementsByTagName('iframe');
      for (var i=0;i<ifs.length;i++){
        try{
          var sub = ifs[i].contentDocument;
          if (!sub) continue;
          var t = findIframe(sub);
          if (t){ target = t; break; }
          q.push(sub);
        }catch(e){}
      }
      if (target) break;
    }
  }

  if (target){
    var url = path;
    if (!/^(?:https?:)?\/\//i.test(path)){
      if (path.charAt(0) === '/')
        url = (location.origin || (location.protocol + '//' + location.host)) + path;
    }
    try{ target.src = url; return 'set_iframe_src'; }catch(e){}
  }

  // 3) 退而求其次：找 <a> 觸發 click（onclick 或連結文字）
  var links = document.querySelectorAll('a');
  for (var i=0;i<links.length;i++){
    var a = links[i];
    var oc = a.getAttribute('onclick') || '';
    if (oc.indexOf('openNaviToIframe') >= 0 && oc.indexOf(path) >= 0){ a.click(); return 'clicked_anchor'; }
    var txt = (a.textContent || '').trim();
    if (txt.indexOf('進廠確認單清單') >= 0){ a.click(); return 'clicked_text'; }
  }
  return 'not_found';
})(" + JsStr(path) + "," + JsStr(iframeId) + @");";

            await webView.CoreWebView2.ExecuteScriptAsync(js);
        }


        // 方便呼叫的封裝：就是你這次要開的頁
        private Task OpenFactoryConfirmListAsync()
            => OpenInIframeAsync("/Frontend/CLE/CLE1040Q00", "frameid");

        private async void 開啟進場確認單ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await OpenFactoryConfirmListAsync();
        }


        private async Task FillEntryAndQueryAsync(string entryNo, bool runQuery = true, bool highlight = true)
        {
            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.Settings.IsScriptEnabled = true;

            string js = @"
(function(val, doQuery, hl){
  function visible(el){
    if(!el) return false;
    var cs = getComputedStyle(el), r = el.getBoundingClientRect();
    return cs.visibility!=='hidden' && cs.display!=='none' && r.width>0 && r.height>0 && !el.disabled && !el.readOnly;
  }
  function setVal(el, v){
    if(!el) return false;
    try{
      el.focus();
      el.value = v;
      el.dispatchEvent(new Event('input', {bubbles:true}));
      el.dispatchEvent(new Event('change', {bubbles:true}));
      el.blur();
      if(hl){ var old=el.style.outline; el.style.outline='2px solid #22c55e'; setTimeout(function(){el.style.outline=old;},800); }
      return true;
    }catch(e){ return false; }
  }
  function tryQuery(win, doc){
    // 1) 先找按鈕
    var btn = doc.getElementById('btnQuery') || doc.querySelector('button#btnQuery,button[name=btnQuery],button[onclick*=tableDraw]');
    if(btn && visible(btn)){ btn.click(); return true; }
    // 2) 直接呼叫函式（若存在）
    try{
      if (typeof win.ShowConfirmActualMessage==='function') win.ShowConfirmActualMessage();
      if (typeof win.tableDraw==='function'){
        if (win.queryTable) win.tableDraw(win.queryTable, 'QueryForm');
        if (win.queryQueryCleEntryWeight) win.tableDraw(win.queryQueryCleEntryWeight, '', win._queryQueryCleEntryWeightConfig);
      }
      return true;
    }catch(e){}
    return false;
  }
  function work(win){
    try{
      var doc = win.document;
      var box = doc.getElementById('EntryNo') || doc.querySelector('input[name=EntryNo]');
      var filled = setVal(box, val);
      if (doQuery) tryQuery(win, doc);
      // 遞迴同源 iframe
      var ifs = doc.getElementsByTagName('iframe');
      for (var i=0;i<ifs.length;i++){
        try{ if (work(ifs[i].contentWindow)) filled = true; }catch(e){}
      }
      return filled;
    }catch(e){ return false; }
  }
  return work(window);
})(" + JsStr(entryNo) + "," + (runQuery ? "true" : "false") + "," + (highlight ? "true" : "false") + @");";
            await webView.CoreWebView2.ExecuteScriptAsync(js);
        }

        private async void 填入單號後查詢ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tbNavigate.Text.Length <= 3)
            {
                int k = Convert.ToInt32(tbNavigate.Text);
                //string orderno = GetOrderByIndex(k, out int total);
                string orderno = MainForm.arrOrders6[k - 1] as string;

                //string orderno = MainForm.arrOrders6[k-1]?.Trim();
                await FillEntryAndQueryAsync(orderno, runQuery: true); // 或 false
            }
            else
            {
                await FillEntryAndQueryAsync(tbNavigate.Text, runQuery: true); // 或 false
            }
        }


        // 讀第 index 筆（1-based）。回傳 null 表示超出範圍或檔案不存在。
        private string GetOrderByIndex(int index, out int totalCount)
        {
            totalCount = 0;
            if (!File.Exists(OrdersFilePath)) return null;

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
                }

                totalCount = list.Count;
                if (index < 1 || index > totalCount) return null;
                return list[index - 1];
            }
        }

        // 從字串取出「前導數字」，支援 "1"、"1:"、"1  "、"1,xxx" 等
        private static bool TryGetLeadingIndex(string text, out int index)
        {
            index = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            var token = text.Trim().Split(new[] { ':', ' ', ',', '，' }, 2, StringSplitOptions.RemoveEmptyEntries)[0];
            return int.TryParse(token, out index);
        }
        //上面是載入單號
        //新辨識
        private TaskCompletionSource<string> _captchaTcs;

        private async Task<string> RefreshCaptchaAndGetBase64Async()
        {
            await webView.EnsureCoreWebView2Async();
            _captchaTcs = new TaskCompletionSource<string>();
            // 嘗試在主文件執行（若頁面裝載在 iframe，你也可改成先定位 iframe 再 eval）
            await webView.CoreWebView2.ExecuteScriptAsync("__refreshCaptchaAndSend();");
            //await webView.CoreWebView2.ExecuteScriptAsync("__refreshCaptchaAndSend && __refreshCaptchaAndSend();");
            return await _captchaTcs.Task; // 取得 base64
        }
        private static string RandomCode(int len = 5)
        {
            const string pool = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var r = new Random();
            var sb = new StringBuilder(len);
            for (int i = 0; i < len; i++) sb.Append(pool[r.Next(pool.Length)]);
            return sb.ToString();
        }
        private string SaveCaptchaPng(string base64)
        {
            byte[] bytes = Convert.FromBase64String(base64);
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "captchas");
            Directory.CreateDirectory(dir);
            string name = $"{DateTime.Now:yyyyMMdd_HHmmss}_{RandomCode(5)}.png";
            string path = Path.Combine(dir, name);
            File.WriteAllBytes(path, bytes);
            return path;
        }

        private void 辨識驗證碼ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(txtvX.Text, out int cx) || !int.TryParse(txtvY.Text, out int cy))
            {
                //送出按鈕ToolStripMenuItem_Click(sender, EventArgs.Empty);
                return;
            }
            //await Task.Delay(5000);
            int left = cx - showvpanel.Width / 2;
            int top = cy - showvpanel.Height / 2;
            showvpanel.Visible = false;
            var basis = showvpanel.Parent ?? this;   // 若無父容器就用表單本身
            MouseClicker.ClickAtClient(basis, cx, cy);

            Debug.Print(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));

            //await EnsureCaptchaHelperInstalledNowAsync();  // 保證現在這一頁有函式
            //RegisterCaptchaMessageHandler();               // 你的 WebMessage handler
            //var b64 = await RefreshCaptchaAndGetBase64Async2(8000); // 這時就會成功回傳最新圖片
            //var t = await webView.CoreWebView2.ExecuteScriptAsync("(typeof window.__refreshCaptchaAndSend)");

            //var file = SaveCaptchaPng(b64);        

            //string script = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ocr.py");
            //string code = await RunPythonRecognizerAsync(file, script /*, pythonExe: @"C:\Python311\python.exe"*/);


            //var dbg = await webView.CoreWebView2.ExecuteScriptAsync("!!document.getElementById('VerificationCode') || !!document.querySelector('input[name=VerificationCode]')");

            //await SC5(smooth: true); 
            //if (!string.IsNullOrEmpty(code))
            //    await FillVerificationCodeAsync(code, highlight: true);

            //else
            //    _logger.Info($"({_initialIndex})辨識失敗，請手動輸入或檢查 ocr.py。");



        }

        private async Task<string> RefreshCaptchaAndGetBase64Async2(int timeoutMs = 8000)
        {
            await webView.EnsureCoreWebView2Async();
            _captchaTcs?.TrySetCanceled();
            _captchaTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

            await webView.CoreWebView2.ExecuteScriptAsync("__refreshCaptchaAndSend && __refreshCaptchaAndSend();");
            Debug.WriteLine("deshy");
            var done = await Task.WhenAny(_captchaTcs.Task, Task.Delay(timeoutMs));
            if (done != _captchaTcs.Task) throw new TimeoutException("等待驗證碼逾時（可能找不到圖片或未安裝 helper）。");
            return await _captchaTcs.Task;
        }

        private async Task EnsureCaptchaHelperInstalledNowAsync()
        {
            await webView.EnsureCoreWebView2Async();

            // 1) 讓未來載入的每個文件都有（舊版若不支援 frame 預注入就忽略）
            string helper = @"
(function(){
  function sleep(ms){ return new Promise(function(r){ setTimeout(r,ms); }); }

  function findImg(doc){
    var im = doc.getElementById('imCode') || doc.querySelector('img[name=imgCode]');
    if (im) return im;
    var ifs = doc.getElementsByTagName('iframe');
    for (var i=0;i<ifs.length;i++){
      try{
        var d = ifs[i].contentDocument; if (!d) continue;
        im = findImg(d); if (im) return im;
      }catch(e){}
    }
    return null;
  }

  function captureB64(img){
    try{
      var w = img.naturalWidth || img.width, h = img.naturalHeight || img.height;
      if (!w || !h) return '';
      var c = document.createElement('canvas');
      c.width = w; c.height = h;
      var ctx = c.getContext('2d');
      ctx.drawImage(img, 0, 0, w, h);
      return (c.toDataURL('image/png') || '').split(',')[1] || '';
    }catch(e){ return ''; }
  }

  async function refreshAndSendExact(){
    try{
      var img = findImg(document);
      if(!img){
        window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_error:no_img');
        return 'no_img';
      }

      // 先記錄舊圖像素，用來確認是否真的換圖
      var before = captureB64(img);

      // 觸發頁面刷新
      try{ if (typeof ReloadPic === 'function') ReloadPic(); }catch(e){}

      // 強制避快取
      var base = (img.getAttribute('src')||'').split('?')[0] || '/Frontend/CLE/CleVerificationCode';
      var b64 = before, changed = false;

      for (var i=0; i<12; i++){
        img.src = base + '?t=' + Date.now() + '&r=' + Math.random();
        await new Promise(function(res){ img.addEventListener('load', function(){res();}, {once:true}); });
        b64 = captureB64(img);
        if (b64 && b64 !== before){ changed = true; break; }
        await sleep(120);
      }

      window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_b64:' + (b64||''));
      return changed ? 'ok_changed' : 'ok_same';
    }catch(err){
      try{ window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_error:' + (''+err)); }catch(_){}
      return 'err';
    }
  }

  // 對當前文件暴露
  window.__refreshCaptchaAndSend = refreshAndSendExact;
})();";

            await webView.EnsureCoreWebView2Async();
            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(helper);

            // 當前頁若還沒有就直接注入一次
            var kind = (await webView.CoreWebView2.ExecuteScriptAsync("(typeof window.__refreshCaptchaAndSend)")).Trim('"');
            if (!string.Equals(kind, "function", StringComparison.OrdinalIgnoreCase))
                await webView.CoreWebView2.ExecuteScriptAsync(helper);

        }

        private async Task FillVerificationCodeAsync(string code, bool highlight = true)
        {
            if (string.IsNullOrWhiteSpace(code)) return;
            await webView.EnsureCoreWebView2Async();

            // 這段 JS 會在「目前執行的文件」中：遞迴搜尋同源子 iframe → 找到欄位 → 模擬鍵入
            string jsFill = @"
                (function(val, hl){
                  function visible(el){
                    if(!el) return false;
                    var cs = getComputedStyle(el), r = el.getBoundingClientRect();
                    return cs.visibility!=='hidden' && cs.display!=='none' && r.width>0 && r.height>0 && !el.disabled && !el.readOnly;
                  }
                  function byLabel(doc){
                    var labs = doc.querySelectorAll('label');
                    for (var i=0;i<labs.length;i++){
                      var t=(labs[i].textContent||'').trim();
                      if(!t) continue;
                      if(/驗證碼|驗證|captcha|code/i.test(t)){
                        var forId=labs[i].getAttribute('for');
                        if(forId){ var el=doc.getElementById(forId); if(el) return el; }
                        var inp=labs[i].querySelector('input'); if(inp) return inp;
                      }
                    }
                    return null;
                  }
                  function pickBox(doc){
                    var el = doc.getElementById('VerificationCode')
                          || doc.querySelector('input[name=VerificationCode]')
                          || doc.querySelector('input[placeholder*=""驗證碼"" i]')
                          || byLabel(doc);
                    return (el && visible(el)) ? el : null;
                  }
                  function fireKey(el,type,ch){
                    try{ el.dispatchEvent(new KeyboardEvent(type,{bubbles:true,cancelable:true,key:ch,char:ch})); }catch(e){}
                  }
                  function typeValue(el,text){
                    if(!el) return false;
                    try{
                      el.scrollIntoView({block:'center'}); el.focus();
                      el.value=''; el.dispatchEvent(new Event('input',{bubbles:true}));
                      for(var i=0;i<text.length;i++){
                        var ch=text.charAt(i);
                        fireKey(el,'keydown',ch); fireKey(el,'keypress',ch);
                        el.value = el.value + ch;
                        el.dispatchEvent(new Event('input',{bubbles:true}));
                        fireKey(el,'keyup',ch);
                      }
                      el.dispatchEvent(new Event('change',{bubbles:true}));
                      if(hl){ var old=el.style.outline; el.style.outline='2px solid #22c55e'; setTimeout(function(){el.style.outline=old;},900); }
                      el.blur();
                      return true;
                    }catch(e){ return false; }
                  }
                  function work(doc){
                    var box = pickBox(doc);
                    if (box) return {found:true, ok:typeValue(box,val)};
                    // 同源子 iframe 遞迴
                    var ifs = doc.getElementsByTagName('iframe');
                    for (var i=0;i<ifs.length;i++){
                      try{
                        var d = ifs[i].contentDocument;
                        if (!d) continue;
                        var r = work(d);
                        if (r.found) return r;
                      }catch(e){}
                    }
                    return {found:false, ok:false};
                  }
                  var r = work(document);
                  return JSON.stringify(r);
                })(" + JsStringForJsArg("{CODE}") + "," + (highlight ? "true" : "false") + @");";

            jsFill = jsFill.Replace("{CODE}", code);

            // 1) 先在主文件執行
            var retTop = await webView.CoreWebView2.ExecuteScriptAsync(jsFill);
            //await SC1();
            if (IsOk(retTop)) return;

            // 2) 再嘗試對每個 frame 執行（相容舊版：用反射呼叫 GetFrames）
            try
            {
                var getFrames = webView.CoreWebView2.GetType().GetMethod("GetFrames", Type.EmptyTypes);
                if (getFrames != null)
                {
                    foreach (var f in (System.Collections.IEnumerable)getFrames.Invoke(webView.CoreWebView2, null))
                    {
                        try
                        {
                            var exec = f.GetType().GetMethod("ExecuteScriptAsync", new[] { typeof(string) });
                            if (exec != null)
                            {
                                var task = (Task<string>)exec.Invoke(f, new object[] { jsFill });
                                var ret = await task;
                                //await SC1();
                                if (IsOk(ret)) return;
                            }
                        }
                        catch { /* 個別 frame 失敗略過 */ }
                    }
                }
                else
                {
                    // 沒有 GetFrames 的舊版：至少在同源 iframe 廣播一次
                    string broadcast = @"
                        (function(fnStr){
                          try{
                            var ifs = document.getElementsByTagName('iframe');
                            for (var i=0;i<ifs.length;i++){
                              try{
                                var w = ifs[i].contentWindow;
                                if (w && w.eval){ w.eval(fnStr); }
                              }catch(e){}
                            }
                          }catch(e){}
                          return true;
                        })(" + JsStringForJsArg(jsFill) + ");";
                    await webView.CoreWebView2.ExecuteScriptAsync(broadcast);
                }
            }
            catch { /* 整體失敗，交給下方診斷 */ }

            // ---- 若還是不行，印出診斷資訊幫你找原因 ----
            System.Diagnostics.Debug.WriteLine("[VCODE fill] top=" + retTop);
            //System.Windows.Forms.MessageBox.Show("找不到驗證碼欄位（可能在跨網域 iframe）。請手動輸入或告知我該 iframe 的網域/ID。");

            bool IsOk(string r)
            {

                // 期望 {"found":true,"ok":true}
                if (string.IsNullOrEmpty(r)) return false;
                return r.Contains("\"ok\":true");
            }

        }



        private static string JsStringForJsArg(string s)
        {
            if (s == null) return "null";
            var sb = new StringBuilder("\"");
            foreach (var ch in s)
            {
                switch (ch)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '\"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default: sb.Append(ch); break;
                }
            }
            sb.Append("\"");
            return sb.ToString();
        }

        private async Task InstallCaptchaHelperAsync()
        {
            if (_captchaHelperInstalled) return;
            await webView.EnsureCoreWebView2Async();

            string helper = @"
(function(){
  function sleep(ms){ return new Promise(function(r){ setTimeout(r,ms); }); }

  function findImg(doc){
    var im = doc.getElementById('imCode') || doc.querySelector('img[name=imgCode]');
    if (im) return im;
    var ifs = doc.getElementsByTagName('iframe');
    for (var i=0;i<ifs.length;i++){
      try{
        var d = ifs[i].contentDocument; if (!d) continue;
        im = findImg(d); if (im) return im;
      }catch(e){}
    }
    return null;
  }

  function captureB64(img){
    try{
      var w = img.naturalWidth || img.width, h = img.naturalHeight || img.height;
      if (!w || !h) return '';
      var c = document.createElement('canvas');
      c.width = w; c.height = h;
      var ctx = c.getContext('2d');
      ctx.drawImage(img, 0, 0, w, h);
      return (c.toDataURL('image/png') || '').split(',')[1] || '';
    }catch(e){ return ''; }
  }

  async function refreshAndSendExact(){
    try{
      var img = findImg(document);
      if(!img){
        window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_error:no_img');
        return 'no_img';
      }

      // 先記錄舊圖像素，用來確認是否真的換圖
      var before = captureB64(img);

      // 觸發頁面刷新
      try{ if (typeof ReloadPic === 'function') ReloadPic(); }catch(e){}

      // 強制避快取
      var base = (img.getAttribute('src')||'').split('?')[0] || '/Frontend/CLE/CleVerificationCode';
      var b64 = before, changed = false;

      for (var i=0; i<12; i++){
        img.src = base + '?t=' + Date.now() + '&r=' + Math.random();
        await new Promise(function(res){ img.addEventListener('load', function(){res();}, {once:true}); });
        b64 = captureB64(img);
        if (b64 && b64 !== before){ changed = true; break; }
        await sleep(120);
      }

      window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_b64:' + (b64||''));
      return changed ? 'ok_changed' : 'ok_same';
    }catch(err){
      try{ window.chrome && window.chrome.webview && window.chrome.webview.postMessage('captcha_error:' + (''+err)); }catch(_){}
      return 'err';
    }
  }

  // 對當前文件暴露
  window.__refreshCaptchaAndSend = refreshAndSendExact;
})();";

        }


        // 範例：呼叫你的辨識程式（傳回 4 碼字串）
        private static string Quote(string s) => "\"" + s.Replace("\"", "\\\"") + "\"";

        private static string ResolvePythonExe(string preferred = null)
        {
            if (!string.IsNullOrWhiteSpace(preferred) && File.Exists(preferred)) return preferred;
            // 交給 Windows Python Launcher 或 PATH
            return "python"; // 若系統沒有 py，可改成 "python" 或直接給完整路徑
        }

        /// <summary>
        /// 呼叫 python 腳本辨識圖片，擷取 4 碼回傳。失敗回傳空字串。
        /// </summary>
        private async Task<string> RunPythonRecognizerAsync(
            string imagePath,
            string scriptPath,
            string pythonExe = null,
            string extraArgs = "",
            int timeoutMs = 10000)
        {
            if (!File.Exists(imagePath)) return "";
            if (!File.Exists(scriptPath)) throw new FileNotFoundException("找不到 OCR 腳本", scriptPath);

            string py = ResolvePythonExe(pythonExe);
            string args = $"{Quote(scriptPath)} {(string.IsNullOrWhiteSpace(extraArgs) ? "" : extraArgs + " ")}{Quote(imagePath)}";

            var psi = new ProcessStartInfo
            {
                FileName = py,
                Arguments = args,
                WorkingDirectory = Path.GetDirectoryName(scriptPath),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            string stdout = "", stderr = "";
            int exitCode = -1;

            await Task.Run(() =>
            {
                using (var p = Process.Start(psi))
                {
                    // 簡單輸出量 ReadToEnd 即可（你的程式只印 4 碼）
                    stdout = p.StandardOutput.ReadToEnd();
                    stderr = p.StandardError.ReadToEnd();
                    if (!p.WaitForExit(timeoutMs))
                    {
                        try { p.Kill(); } catch { }
                        throw new TimeoutException("OCR 腳本逾時");
                    }
                    exitCode = p.ExitCode;
                }
            });

            // 擷取 4 位數字；若腳本只輸出四碼，這行也能抓到
            var m = Regex.Match((stdout ?? "").Trim(), @"\b(\d{4})\b");
            if (m.Success) return m.Groups[1].Value;

            // 需要除錯時可暫時 MessageBox 看 stderr
            Debug.WriteLine($"[OCR stderr] {stderr}");
            return "";
        }


        private void RegisterCaptchaMessageHandler()
        {
            if (_captchaHandlerRegistered) return;

            webView.CoreWebView2.WebMessageReceived += (s, e) =>
            {
                string msg = null;

                // 先嘗試新版 API（用反射避免編譯期依賴）
                try
                {
                    var m = e.GetType().GetMethod("TryGetWebMessageAsString", new[] { typeof(string).MakeByRefType() });
                    if (m != null)
                    {
                        object[] args = new object[] { null };
                        bool ok = (bool)m.Invoke(e, args);
                        if (ok) msg = args[0] as string;
                    }
                }
                catch { }

                // 舊版：從 WebMessageAsJson 取出字串
                if (msg == null)
                {
                    try
                    {
                        var json = e.WebMessageAsJson; // 例如 "\"captcha_b64:XXXX\""
                        if (!string.IsNullOrEmpty(json) && json.Length >= 2 && json[0] == '"' && json[json.Length - 1] == '"')
                            json = json.Substring(1, json.Length - 2);
                        msg = System.Text.RegularExpressions.Regex.Unescape(json ?? string.Empty);
                    }
                    catch { }
                }

                if (string.IsNullOrEmpty(msg)) return;

                if (msg.StartsWith("captcha_b64:", StringComparison.Ordinal))
                    _captchaTcs?.TrySetResult(msg.Substring("captcha_b64:".Length));
                else if (msg.StartsWith("captcha_error:", StringComparison.Ordinal))
                    _captchaTcs?.TrySetException(new Exception(msg.Substring("captcha_error:".Length)));
            };

            _captchaHandlerRegistered = true;
        }


        //找送出按鈕




        private async void 送出按鈕ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //await webView.EnsureCoreWebView2Async();
            //await webView.CoreWebView2.ExecuteScriptAsync(
            //    "var b=document.getElementById('btnInsert'); if(b){b.click(); 'ok'}else{'no'}");
            await ClickBtnInsertAsync();
            //await ClickSubmitAsync();              // 預設找 id="btnInsert"
            //await ClickSubmitStrongAsync("btnInsert");   // 或明確指定
        }

        private async Task ClickBtnInsertAsync()
        {
            await webView.EnsureCoreWebView2Async();
            string js = @"
            (function(){
              function vis(el){ if(!el) return false; var cs=getComputedStyle(el), r=el.getBoundingClientRect();
                return cs.visibility!=='hidden' && cs.display!=='none' && r.width>0 && r.height>0 && !el.disabled; }
              function unDisable(el){ try{ el.disabled=false; el.removeAttribute('disabled');
                if(el.classList) el.classList.remove('disabled'); }catch(e){} }
              function clickSeq(el){
                try{
                  el.scrollIntoView({block:'center',inline:'nearest'});
                  var r=el.getBoundingClientRect();
                  var o={bubbles:true,cancelable:true,view:window,clientX:r.left+r.width/2,clientY:r.top+r.height/2};
                  ['pointerdown','mousedown','mouseup','click'].forEach(function(t){ try{ el.dispatchEvent(new MouseEvent(t,o)); }catch(e){} });
                  return true;
                }catch(e){ return false; }
              }
              function findIn(doc){
                var el = doc.getElementById('btnInsert');
                if(el && vis(el)) return el;
                // 後備：找文字含「送出」的按鈕
                var list = doc.querySelectorAll('button, input[type=button], input[type=submit]');
                for(var i=0;i<list.length;i++){
                  var e=list[i]; if(!vis(e)) continue;
                  var t=((e.textContent||e.value||'')+'').trim();
                  if(t.indexOf('送出')>=0) return e;
                }
                return null;
              }
              function work(win){
                try{
                  var doc=win.document;
                  var btn=findIn(doc);
                  if(btn){ unDisable(btn); return {found:true, ok:clickSeq(btn)}; }
                  // 同源 iframe 遞迴
                  var ifs=doc.getElementsByTagName('iframe');
                  for(var i=0;i<ifs.length;i++){
                    try{ var r=work(ifs[i].contentWindow); if(r.found) return r; }catch(e){}
                  }
                }catch(e){}
                return {found:false, ok:false};
              }
              return JSON.stringify(work(window));
            })();";
            var ret = await webView.CoreWebView2.ExecuteScriptAsync(js);
            System.Diagnostics.Debug.WriteLine("[ClickBtnInsert] " + ret); // 期待 {"found":true,"ok":true}
        }
        //two step


        private async Task<bool> PreLocateBtnAsync()
        {
            await webView.EnsureCoreWebView2Async();
            string js = @"
            (function(){
              function vis(el){ if(!el) return false; const cs=getComputedStyle(el), r=el.getBoundingClientRect();
                return cs.visibility!=='hidden' && cs.display!=='none' && r.width>0 && r.height>0 && !el.disabled; }
              function pickInDoc(doc){
                let el = doc.getElementById('btnInsert');
                if(el && vis(el)) return el;
                const list = doc.querySelectorAll('button,[role=button],input[type=submit],input[type=button]');
                for(const e of list){
                  if(!vis(e)) continue;
                  const txt=(e.textContent||e.value||'').trim();
                  const aria=(e.getAttribute('aria-label')||e.getAttribute('title')||'').trim();
                  if(txt.includes('送出') || aria.includes('送出')) return e;
                }
                // shadowRoot 簡掃（可視需要加強）
                for(const host of doc.querySelectorAll('*')){
                  const sr = host.shadowRoot;
                  if(sr){
                    const e = sr.querySelector('#btnInsert,button,[role=button],input[type=submit],input[type=button]');
                    if(e && vis(e)){
                      const txt=(e.textContent||e.value||'').trim();
                      const aria=(e.getAttribute('aria-label')||e.getAttribute('title')||'').trim();
                      if(e.id==='btnInsert' || txt.includes('送出') || aria.includes('送出')) return e;
                    }
                  }
                }
                return null;
              }
              function work(win){
                try{
                  const doc=win.document;
                  const btn=pickInDoc(doc);
                  if(btn) return {found:true, btn, win};
                  for(const f of doc.getElementsByTagName('iframe')){
                    try{
                      const r=work(f.contentWindow);
                      if(r.found) return r;
                    }catch(e){}
                  }
                }catch(e){}
                return {found:false};
              }

              const r = work(window);
              if(!r.found) return {ok:false, reason:'not found or cross-origin'};
              // 標記並產生 token
              const token = 'deshy_' + Math.random().toString(36).slice(2) + Date.now();
              try { r.btn.dataset.deshyKey = token; } catch(e){}
              // 預先把中心點座標記下（可選）
              const b = r.btn.getBoundingClientRect();
              return {ok:true, token, rect:{x:b.left+b.width/2, y:b.top+b.height/2}};
            })();";
            var ret = await webView.CoreWebView2.ExecuteScriptAsync(js);
            try
            {
                var obj = System.Text.Json.JsonDocument.Parse(ret).RootElement;
                bool ok = obj.GetProperty("ok").GetBoolean();
                if (!ok) return false;
                _cachedBtnToken = obj.GetProperty("token").GetString();
                System.Diagnostics.Debug.WriteLine("[PreLocate] token=" + _cachedBtnToken);
                return true;
            }
            catch { return false; }
        }








        //teo step end
        private void 定時驗證碼ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            var timeText = "09:27:01.500";
            var target = TimeSpan.ParseExact(timeText, @"hh\:mm\:ss\.fff", System.Globalization.CultureInfo.InvariantCulture);
            Vcodetimer = new TimerClass1(target);
            
            Vcodetimer.Due += () =>
            {

                //int dtime = (bNO - 1) * 100;

                //System.Threading.Thread.Sleep(dtime);
            
                if (!int.TryParse(txtvX.Text, out int cx) || !int.TryParse(txtvY.Text, out int cy))
                {
                    if (MainForm.isclicked == true)
                    {
                        辨識驗證碼ToolStripMenuItem_Click(sender, EventArgs.Empty);
                        lbvcode.Text = $"{DateTime.Now.ToString("HH:mm:ss.fff")}";
                    }
                    return;
                }
                
                int left = cx - showvpanel.Width / 2;
                int top = cy - showvpanel.Height / 2;


                if (MainForm.isclicked == true)
                {
                    showvpanel.Visible = false;
                    var basis = showvpanel.Parent ?? this;
                    MouseClicker.ClickAtClient(basis, cx, cy);
                    lbvcode.Text = $"{DateTime.Now.ToString("HH:mm:ss.fff")}";
                }
                
            };
            Vcodetimer.Start();
        }

        private void 定時送出按鈕ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TimeSpan d1 = TimerClass1.readfile();  //非讀檔案了

            Debug.WriteLine(d1.ToString());
            
            Sendtimer = new TimerClass1(d1);
            
            this.Text += "啟動:" + d1.ToString();
            Sendtimer.Due += () =>
            {
                // 這裡**已在 UI 執行緒**，可以安全操作控制項/COM

                //int dtime = (bNO - 1) * 80;
                //Debug.Print("編號:" + bNO.ToString());
                //System.Threading.Thread.Sleep(dtime);
                
                if (!int.TryParse(txtX.Text, out int cx) || !int.TryParse(txtY.Text, out int cy))
                {
                    if (MainForm.isclicked == true)
                    {
                        送出按鈕ToolStripMenuItem_Click(sender, EventArgs.Empty);
                        lbVcodeSend.Text = $"{DateTime.Now.ToString("HH:mm:ss.fff")}";
                    }
                    return;
                }
                //await Task.Delay(5000);
                int left = cx - showpanel.Width / 2;
                int top = cy - showpanel.Height / 2;
                if (MainForm.isclicked == true)
                {
                    showpanel.Visible = false;
                    var basis = showpanel.Parent ?? this;
                    MouseClicker.ClickAtClient(basis, cx, cy);
                    lbVcodeSend.Text = $"{DateTime.Now.ToString("HH:mm:ss.fff")}";
                }

            };
            Sendtimer.Start();

        }

        private async void 一鍵誘惑ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                stateinfo.Text = "自動填入 開始";
                await 自動填入Async();
                await Task.Delay(2000);
                stateinfo.Text = "自動填入 完成";
                await Task.Delay(2000);
                stateinfo.Text = "等九宮格 [按登入] 按ok1";
                await WaitUntilAsync(() => ok1, timeoutMs: 3000000, label: "ok1");
                stateinfo.Text = "開啟進場確認單 ";
                //stateinfo.Text = "自動填入 開始";
                await 開啟進場確認單Async();
                await Task.Delay(2000);
                stateinfo.Text = "單號查詢完成[編輯]";
                await 填入單號後查詢Async();
                await Task.Delay(2000);
                stateinfo.Text = "編輯 ";
                await 編輯Async();
                await Task.Delay(2000);


                var now = DateTime.Now;
                var runAt = now.Date.AddHours(9).AddMinutes(30);

                //if (now > runAt)
                //{
                //    stateinfo.Text = "開始驗證碼送出  按ok2 ";
                //    await WaitUntilAsync(() => ok2, timeoutMs: 300000, label: "ok2");
                //}
                //await WaitUntilAsync(() => ok2, timeoutMs: 300000, label: "ok2");
                stateinfo.Text = "定時驗證碼 開始 ";
                await 定時驗證碼Async();
                stateinfo.Text = "驗證碼完成";
                //await WaitUntilAsync(() => ok3, timeoutMs: 100000, label: "ok3");
                await Task.Delay(1000);
                await SC5(smooth: true); //捲到底
                await Task.Delay(2000);
                stateinfo.Text = "送出按鈕 開始 ";
                await Task.Delay(2000);
                await SC5(smooth: true); //捲到底
                await 定時送出按鈕Async();
                await SC5(smooth: true); //捲到底
                stateinfo.Text = "全部設定完成 ";
            }
            catch (TimeoutException ex)
            {
                MessageBox.Show($"等待逾時：{ex.Message}", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"流程錯誤：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private Task 自動填入Async()
        {
            自動填入ToolStripMenuItem_Click(this, EventArgs.Empty);
            return Task.CompletedTask;
        }

        private Task 開啟進場確認單Async()
        {
            開啟進場確認單ToolStripMenuItem_Click(this, EventArgs.Empty);
            return Task.CompletedTask;
        }

        private Task 填入單號後查詢Async()
        {
            填入單號後查詢ToolStripMenuItem_Click(this, EventArgs.Empty);
            return Task.CompletedTask;
        }

        private Task 定時驗證碼Async()
        {
            定時驗證碼ToolStripMenuItem_Click(this, EventArgs.Empty);

            return Task.CompletedTask;
        }

        private Task 定時送出按鈕Async()
        {
            定時送出按鈕ToolStripMenuItem_Click(this, EventArgs.Empty);
            return Task.CompletedTask;
        }
        private async Task WaitUntilAsync(
            Func<bool> predicate,
            int pollMs = 200,
            int timeoutMs = 90000,
            string label = null,
            CancellationToken ct = default)
        {
            var start = Environment.TickCount;
            while (!predicate())
            {
                if (ct.IsCancellationRequested) ct.ThrowIfCancellationRequested();
                if (Environment.TickCount - start > timeoutMs)
                    throw new TimeoutException(label ?? "條件");
                await Task.Delay(pollMs); // 非阻塞，讓 UI/事件能處理
            }
        }

        private void 單號設定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HandleOrderForm1 handleOrderForm1 = new HandleOrderForm1();
            handleOrderForm1.Show();
        }

        public class ClickResult
        {
            public bool ok { get; set; }
            public string where { get; set; }   // top/iframe
            public string entryId { get; set; } // 解析到的 entryId（若有）
            public string entryNo { get; set; } // 解析到的 單號（若有）
            public string reason { get; set; }  // 失敗原因（debug 用）
        }

        /// <summary>
        /// 在 #frameid 內的 #queryTable 第一列，點第一顆可見的「編輯」按鈕。
        /// 會優先選擇 onclick 內含 EditE20Option/EditE00Option/EditE40Option/Edit41EOption 的按鈕。
        /// </summary>
        /// 


        private Task 編輯Async()
        {
            編輯ToolStripMenuItem_Click(this, EventArgs.Empty);
            return Task.CompletedTask;
        }
        public static async Task<string> ClickFirstEditAsync(WebView2 webView)
        {
            string js = @"
            (function(){
              function visible(el){
                if(!el) return false;
                const cs = getComputedStyle(el), r = el.getBoundingClientRect();
                return cs.display !== 'none' && cs.visibility !== 'hidden' &&
                       r.width > 0 && r.height > 0 && !el.disabled;
              }
              function clickFirstEdit(doc){
                const btns = Array.from(doc.querySelectorAll('button.btn.btn-success'))
                  .filter(b => (b.textContent||'').trim() === '編輯' && visible(b));
                if(btns.length){
                  btns[0].click();
                  return true;
                }
                return false;
              }

              if(clickFirstEdit(document)) return 'clicked-top';

              const ifr = document.querySelector('#frameid');
              if(ifr && ifr.contentDocument){
                if(clickFirstEdit(ifr.contentDocument)) return 'clicked-iframe';
              }

              return 'not-found';
            })();";

            var raw = await webView.CoreWebView2.ExecuteScriptAsync(js);
            return raw?.Trim('"'); // WebView2 會包雙引號，這裡去掉
        }

        private async void 編輯ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //string result = await ClickFirstEditAsync(webView);
            //MessageBox.Show("結果：" + result);
            await ClickFirstEditAsync(webView);


        }



        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        //{
        //    if (keyData == (Keys.Alt | Keys.Q))
        //    {
        //        DoAltQ();
        //        return true; // 攔截，不往下傳
        //    }
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}

        //private void DoAltQ()
        //{
        //    var p = Cursor.Position;
        //    xcode = p.X;
        //    ycode = p.Y;
        //    txtX.Text = xcode.ToString();
        //    txtY.Text = ycode.ToString();
        //    txtX.BackColor = Color.LightGray;
        //    txtY.BackColor = Color.LightGray;
        //    Debug.WriteLine($"(x,y)=({xcode},{ycode})");
        //}

        public static void SetClipboardTextSafe(string text)
        {
            if (text == null) text = string.Empty;
            lock (_clipLock) // 同程式內避免同時搶
            {
                // copy=true 讓資料在本程式結束後仍保留於剪貼簿
                // retryTimes=10、retryDelay=50ms：忙線就重試
                Clipboard.SetDataObject(text, copy: true, retryTimes: 10, retryDelay: 50);
            }
        }



        // 小浮標「ok」1 秒自動消失
        void ShowOkBadge(Control anchor)
        {
            var ok = new Label
            {
                AutoSize = true,
                Text = "ok",
                BackColor = Color.FromArgb(220, 255, 230, 120),
                ForeColor = Color.Black,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };
            var parent = anchor.Parent;
            parent.Controls.Add(ok);
            ok.BringToFront();
            ok.Location = new Point(anchor.Right + 4, anchor.Top - 2);

            var t = new System.Windows.Forms.Timer { Interval = 1000 };
            t.Tick += (s, e) => { t.Stop(); t.Dispose(); ok.Dispose(); };
            t.Start();
        }

        // 小浮標：顯示 showpanel 中心點座標，1 秒後自動消失
        void ShowCenterBadge(Control anchor, bool showScreenCoords = false)
        {
            // 1) 算中心點
            var centerParent = new Point(anchor.Left + anchor.Width / 2,
                                         anchor.Top + anchor.Height / 2);

            // 2) 要顯示哪種座標
            string text;
            if (showScreenCoords)
            {
                var scr = anchor.PointToScreen(new Point(anchor.Width / 2, anchor.Height / 2));
                text = $"({scr.X},{scr.Y})";
                xcode = scr.X;
                ycode = scr.Y;
                txtX.Text = scr.X.ToString();
                txtY.Text = scr.Y.ToString();
            }
            else
            {
                text = $"({centerParent.X},{centerParent.Y})";
                xcode = centerParent.X;
                ycode = centerParent.Y;
                txtX.Text = centerParent.X.ToString();
                txtY.Text = centerParent.Y.ToString();
            }

            // 3) 產生浮標
            var parent = anchor.Parent;
            var badge = new Label
            {
                AutoSize = true,
                Text = text,
                BackColor = Color.FromArgb(220, 32, 32, 32),
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };
            parent.Controls.Add(badge);
            badge.BringToFront();

            // 置於中心點右側一點點
            var sz = TextRenderer.MeasureText(badge.Text, badge.Font);
            badge.Location = new Point(centerParent.X + 8, centerParent.Y - sz.Height / 2);

            // 4) 1 秒後自動移除
            var t = new System.Windows.Forms.Timer { Interval = 2000 };
            t.Tick += (s, e) => { t.Stop(); t.Dispose(); badge.Dispose(); };
            t.Start();
        }

        void ShowvCenterBadge(Control anchor, bool showScreenCoords = false)
        {
            // 1) 算中心點
            var centerParent = new Point(anchor.Left + anchor.Width / 2,
                                         anchor.Top + anchor.Height / 2);

            // 2) 要顯示哪種座標
            string text;
            if (showScreenCoords)
            {
                var scr = anchor.PointToScreen(new Point(anchor.Width / 2, anchor.Height / 2));
                text = $"({scr.X},{scr.Y})";
                vxcode = scr.X;
                vycode = scr.Y;
                txtvX.Text = scr.X.ToString();
                txtvY.Text = scr.Y.ToString();
            }
            else
            {
                text = $"({centerParent.X},{centerParent.Y})";
                vxcode = centerParent.X;
                vycode = centerParent.Y;
                txtvX.Text = centerParent.X.ToString();
                txtvY.Text = centerParent.Y.ToString();
            }

            // 3) 產生浮標
            var parent = anchor.Parent;
            var badge = new Label
            {
                AutoSize = true,
                Text = text,
                BackColor = Color.FromArgb(220, 32, 32, 32),
                ForeColor = Color.White,
                Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold)
            };
            parent.Controls.Add(badge);
            badge.BringToFront();

            // 置於中心點右側一點點
            var sz = TextRenderer.MeasureText(badge.Text, badge.Font);
            badge.Location = new Point(centerParent.X + 8, centerParent.Y - sz.Height / 2);

            // 4) 1 秒後自動移除
            var t = new System.Windows.Forms.Timer { Interval = 2000 };
            t.Tick += (s, e) => { t.Stop(); t.Dispose(); badge.Dispose(); };
            t.Start();
        }
        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            showpanel.Location = new Point(0, 0);
        }

        private void 寫入座標ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveXYToFile();
        }

        private void 讀取座標ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadXYFromFile();
        }

        private string GetXYFilePath()
        {
            if (!_initialIndex.HasValue)
                throw new InvalidOperationException("_initialIndex 為空，無法決定檔名。");

            string fileName = $"{_initialIndex}.txt";           // 依你的要求：無小數點
                                                                // 若想要副檔名，改成：$"{_initialIndex}.txt"
            string path = @"C:\bk";
            //return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            return Path.Combine(path, fileName);
        }
        private string GetvXYFilePath()
        {
            if (!_initialIndex.HasValue)
                throw new InvalidOperationException("_initialIndex 為空，無法決定檔名。");

            string fileName = $"v{_initialIndex}.txt";           // 依你的要求：無小數點
                                                                 // 若想要副檔名，改成：$"{_initialIndex}.txt"
            string path = @"C:\bk";
            //return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            return Path.Combine(path, fileName);
        }

        // 寫入：兩行（第一行X、第二行Y）
        private void SaveXYToFile()
        {
            string x = (txtX.Text ?? "").Trim();
            string y = (txtY.Text ?? "").Trim();

            var path = GetXYFilePath();
            File.WriteAllLines(path, new[] { x, y }, Encoding.UTF8);
            Debug.WriteLine($"[SaveXY] {path}");
        }
        private void SavevXYToFile()
        {
            string x = (txtvX.Text ?? "").Trim();
            string y = (txtvY.Text ?? "").Trim();

            var path = GetvXYFilePath();
            File.WriteAllLines(path, new[] { x, y }, Encoding.UTF8);
            Debug.WriteLine($"[SavevXY] {path}");
        }

        // 讀取：兩行（第一行X、第二行Y）
        private void LoadXYFromFile()
        {
            var path = GetXYFilePath();
            if (!File.Exists(path))
            {
                MessageBox.Show($"找不到檔案：{path}");
                return;
            }

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length >= 1) txtX.Text = lines[0].Trim();
            if (lines.Length >= 2) txtY.Text = lines[1].Trim();
            Debug.WriteLine($"[LoadXY] {path} -> X={txtX.Text}, Y={txtY.Text}");
        }

        private void LoadvXYFromFile()
        {
            var path = GetvXYFilePath();
            if (!File.Exists(path))
            {
                MessageBox.Show($"找不到檔案：{path}");
                return;
            }

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            if (lines.Length >= 1) txtvX.Text = lines[0].Trim();
            if (lines.Length >= 2) txtvY.Text = lines[1].Trim();
            Debug.WriteLine($"[LoadvXY] {path} -> X={txtvX.Text}, Y={txtvY.Text}");
        }

        private async Task SC1()
        {
            await webView.EnsureCoreWebView2Async();
            await webView.CoreWebView2.ExecuteScriptAsync(@"
            (function(){
                var root = document.scrollingElement || document.documentElement || document.body;
                root.scrollTop = root.scrollHeight;
            })();");
        }

        private async Task SC2(bool smooth = false)
        {
            await webView.EnsureCoreWebView2Async();
            var js = @"
            (function(smooth){
              var root = document.scrollingElement || document.documentElement || document.body;
              var best=null, bestScore=0;
              var nodes = document.querySelectorAll('*');
              for (var i=0;i<nodes.length;i++){
                var el = nodes[i], cs = getComputedStyle(el);
                if (!/auto|scroll/i.test(cs.overflowY)) continue;
                if (el.scrollHeight > el.clientHeight + 2){
                  var score = el.scrollHeight - el.clientHeight;
                  if (score > bestScore){ best = el; bestScore = score; }
                }
              }
              if (best){
                if (smooth) best.scrollTo({top: best.scrollHeight, behavior:'smooth'});
                else best.scrollTop = best.scrollHeight;
              } else {
                if (smooth) root.scrollTo({top: root.scrollHeight, behavior:'smooth'});
                else root.scrollTop = root.scrollHeight;
              }
              return !!best;
            })(%SMOOTH%);";
            js = js.Replace("%SMOOTH%", smooth ? "true" : "false");
            await webView.CoreWebView2.ExecuteScriptAsync(js);
        }

        private async Task SC3()
        {
            await webView.EnsureCoreWebView2Async();
            await webView.CoreWebView2.ExecuteScriptAsync(@"
              (function(){
                function scrollDoc(doc){
                  var root = doc.scrollingElement || doc.documentElement || doc.body;
                  root.scrollTop = root.scrollHeight;
                  var ifs = doc.getElementsByTagName('iframe');
                  for (var i=0;i<ifs.length;i++){
                    try { if (ifs[i].contentDocument) scrollDoc(ifs[i].contentDocument); } catch(e){}
                  }
                }
                try{ scrollDoc(document); }catch(e){}
                return true;
              })();");
        }

        private async Task SC4(int maxSteps = 20, int delayMs = 400)
        {
            await webView.EnsureCoreWebView2Async();

            for (int i = 0; i < maxSteps; i++)
            {
                var heightBefore = await webView.CoreWebView2.ExecuteScriptAsync(@"
            (function(){ var r=document.scrollingElement||document.documentElement||document.body; return r.scrollHeight; })();");

                await webView.CoreWebView2.ExecuteScriptAsync(@"
            (function(){ window.scrollTo(0, (document.scrollingElement||document.documentElement||document.body).scrollHeight); })();");

                await Task.Delay(delayMs);

                var heightAfter = await webView.CoreWebView2.ExecuteScriptAsync(@"
            (function(){ var r=document.scrollingElement||document.documentElement||document.body; return r.scrollHeight; })();");

                if (heightBefore == heightAfter) break; // 高度沒變，應該到底了
            }
        }


        private async Task SC5(bool smooth = true)
        {
            await webView.EnsureCoreWebView2Async();

            var js = @"
                (function(smooth){
                  function getDoc(ifr){
                    try { return ifr.contentDocument || (ifr.contentWindow && ifr.contentWindow.document) || null; }
                    catch(e){ return null; }
                  }
                  function onReady(ifr, cb){
                    var d = getDoc(ifr);
                    if (d && d.readyState === 'complete'){ cb(d); return 'ready'; }
                    ifr.addEventListener('load', function(){ var d2 = getDoc(ifr); if (d2) cb(d2); }, { once:true });
                    return 'scheduled';
                  }
                  function scrollToBottomOfDoc(d){
                    // 找出內層最可能需要滾動的容器；找不到就捲整個文件
                    var best=null, score=0, nodes=d.querySelectorAll('*');
                    for (var i=0;i<nodes.length;i++){
                      var el = nodes[i], cs=getComputedStyle(el);
                      if (!/auto|scroll/i.test(cs.overflowY)) continue;
                      if (el.scrollHeight > el.clientHeight + 2){
                        var s = el.scrollHeight - el.clientHeight;
                        if (s > score){ best = el; score = s; }
                      }
                    }
                    var root = d.scrollingElement || d.documentElement || d.body;
                    var target = best || root;
                    if (smooth && target.scrollTo)
                      target.scrollTo({ top: target.scrollHeight, behavior: 'smooth' });
                    else
                      target.scrollTop = target.scrollHeight;
                    return !!best ? 'scrolled-inner' : 'scrolled-root';
                  }

                  var outer = document.getElementById('frameid');
                  if (!outer) return 'no-outer';

                  // 外層就緒後，處理內層 iframeChild
                  var result = 'scheduled';
                  onReady(outer, function(outerDoc){
                    var inner = outerDoc.getElementById('iframeChild');
                    if (!inner){ result = 'no-inner'; return; }
                    var state = onReady(inner, function(innerDoc){ result = scrollToBottomOfDoc(innerDoc); });
                    if (state === 'ready'){ /* 內層已載好，同步完成 */ }
                  });
                  return result; // 'ready'/'scheduled'，實際滾動完成可能在載入回呼後
                })(" + (smooth ? "true" : "false") + @");";

            var ret = await webView.CoreWebView2.ExecuteScriptAsync(js);
            System.Diagnostics.Debug.WriteLine("[ScrollNestedIframeToBottom] " + ret);
        }
        private async void 捲到底ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //await SC1();
            //await SC2(smooth: true);
            await SC5(smooth: true); // 兩個frame
            //await SC4(maxSteps: 30, delayMs: 500);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            SavevXYToFile();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            LoadvXYFromFile();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            showvpanel.Location = new Point(50, 0);
        }

        private void contextMenuStripSend_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void contextMenuStripvSend_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            LoadXYFromFile();
        }

        private void timerforStepALL_Tick(object sender, EventArgs e)
        {
            if (Timeleft>=0)
            {
                System.Threading.Thread.Sleep(1000);
                labelstep1.Text = $"剩餘{Timeleft}秒開啟自動";
                Timeleft= Timeleft-1;
            }
            else
            {
                timerforStepALL.Stop();
                //panelforTimer.Visible = false;
                一鍵誘惑ToolStripMenuItem_Click(sender, EventArgs.Empty);
            }
        }
        
    }
}
