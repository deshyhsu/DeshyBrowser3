using System;
using System.Globalization;
using System.Threading;
using Timer = System.Threading.Timer;

namespace DeshyBrowser
{
    internal sealed class TimerClass1 : IDisposable
    {
        private TimeSpan _targetOfDay;
        private TimeSpan _clockSkew = TimeSpan.Zero;
        private DateTime _lastTriggerDate = DateTime.MinValue;
        private bool _enabled = false;
        private readonly Timer _poll;
        private readonly int _pollIntervalMs;
        private readonly SynchronizationContext _sync; // ★ 新增：UI 同步內容
        public bool StopAfterTrigger { get; set; } = true;

        public event Action? Due;

        public TimerClass1(string timeOfDay, int pollIntervalMs = 10)
        {
            _sync = SynchronizationContext.Current ?? new SynchronizationContext(); // ★ 捕捉現在（UI）執行緒
            _targetOfDay = ParseTime(timeOfDay);
            _pollIntervalMs = Math.Max(1, pollIntervalMs);
            _poll = new Timer(Poll, null, Timeout.Infinite, Timeout.Infinite);
        }

        public TimerClass1(TimeSpan timeOfDay, int pollIntervalMs = 10)
        {
            _sync = SynchronizationContext.Current ?? new SynchronizationContext(); // ★
            SetTarget(timeOfDay);
            _pollIntervalMs = Math.Max(1, pollIntervalMs);
            _poll = new Timer(Poll, null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Start()
        {
            _enabled = true;
            _poll.Change(_pollIntervalMs, _pollIntervalMs);
        }

        public void Stop()
        {
            _enabled = false;
            _poll.Change(Timeout.Infinite, Timeout.Infinite);
        }

        public void Dispose() => _poll.Dispose();

        public void SetTarget(string timeOfDay) => SetTarget(ParseTime(timeOfDay));
        public void SetTarget(TimeSpan timeOfDay)
        {
            if (timeOfDay < TimeSpan.Zero || timeOfDay >= TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException(nameof(timeOfDay));
            _targetOfDay = timeOfDay;
            _lastTriggerDate = DateTime.MinValue;
        }

        public void SetTargetFromNow(TimeSpan offset)
        {
            var t = (DateTime.Now + _clockSkew + offset).TimeOfDay;
            SetTarget(t);
        }

        public void Calibrate(TimeSpan clockSkew) => _clockSkew = clockSkew;

        public bool IsDue(DateTime? nowLocal = null)
        {
            if (!_enabled) return false;

            var now = (nowLocal ?? DateTime.Now) + _clockSkew;
            var today = now.Date;
            var dueToday = today + _targetOfDay;

            if (now >= dueToday && _lastTriggerDate != today)
            {
                _lastTriggerDate = today;
                if (StopAfterTrigger) Stop();

                // ★ 將事件丟回 UI 執行緒
                var handler = Due;
                if (handler != null)
                    _sync.Post(_ => handler(), null);

                return true;
            }
            return false;
        }

        public TimeSpan GetRemaining(DateTime? nowLocal = null)
        {
            if (!_enabled) return TimeSpan.Zero;

            var now = (nowLocal ?? DateTime.Now) + _clockSkew;
            var today = now.Date;
            var dueToday = today + _targetOfDay;

            if (now <= dueToday) return dueToday - now;
            return (today.AddDays(1) + _targetOfDay) - now;
        }

        public TimeSpan GetSignedDeltaToTodayTarget(DateTime? nowLocal = null)
        {
            var now = (nowLocal ?? DateTime.Now) + _clockSkew;
            return now - (now.Date + _targetOfDay);
        }

        public TimeSpan TargetOfDay => _targetOfDay;
        public TimeSpan CurrentSkew => _clockSkew;
        public bool Enabled => _enabled;

        private void Poll(object? _)
        {
            // ThreadPool（MTA）上只做邏輯判斷；真正觸發時會 Post 回 UI 執行緒
            IsDue();
        }

        private static TimeSpan ParseTime(string s)
        {
            if (TimeSpan.TryParseExact(s,
                new[] { @"hh\:mm\:ss\.fff", @"hh\:mm\:ss" },
                CultureInfo.InvariantCulture, out var ts))
                return ts;
            throw new FormatException("時間格式需為 HH:mm:ss.fff 或 HH:mm:ss");
        }


        public static TimeSpan readfile()
        {
            string timeText = MainForm.gotime;
            TimeSpan targetTime = TimeSpan.ParseExact(timeText, @"hh\:mm\:ss\.fff", null);

            // 測試輸出
            Console.WriteLine($"讀取的時間：{targetTime}");
            return targetTime;

        }

        public static TimeSpan readfilebk()
        {
            string timeText = File.ReadAllText("gotime.txt").Trim();
            TimeSpan targetTime = TimeSpan.ParseExact(timeText, @"hh\:mm\:ss\.fff", null);

            // 測試輸出
            Console.WriteLine($"讀取的時間：{targetTime}");
            return targetTime;

        }
    }
}
