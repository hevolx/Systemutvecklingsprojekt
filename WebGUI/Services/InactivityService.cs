using EmployeePresentation.Services.Interfaces;
using System.Windows.Threading;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Webbversion av EmployeePresentation/Services/InactivityService.cs med samma logik
    /// (2 min timeout, 5 s grace period, kontroll varje sekund). WPF:s InputManager ersätts av
    /// mus-, tangentbords- och touchhändelser i webbläsaren (se restonation.trackActivity i index.html).
    /// </summary>
    public class InactivityService : IInactivityService, IDisposable
    {
        /// <summary>Senaste aktivitet i webbläsaren, för alla instanser.</summary>
        private static event Action? ActivityDetected;

        /// <summary>Anropas från JavaScript vid mus-, tangentbords- och touchhändelser.</summary>
        [Microsoft.JSInterop.JSInvokable]
        public static void ReportActivity() => ActivityDetected?.Invoke();

        private readonly DispatcherTimer _checkTimer;
        private readonly TimeSpan _inactivityTimeout;
        private readonly TimeSpan _gracePeriod;
        private DateTime _lastActivity;
        private DateTime? _inactivityStartTime;
        private Action? _onInactivityTimeout;
        private const int CHECK_INTERVAL_SECONDS = 1;

        public bool IsEnabled { get; private set; }

        public bool IsUserInactive => (DateTime.Now - _lastActivity).TotalSeconds > _gracePeriod.TotalSeconds;

        public TimeSpan? InactiveDuration =>
            _inactivityStartTime.HasValue
                ? DateTime.Now - _inactivityStartTime.Value
                : null;

        public TimeSpan? TimeUntilTimeout
        {
            get
            {
                if (!_inactivityStartTime.HasValue)
                    return null;

                var elapsed = DateTime.Now - _inactivityStartTime.Value;
                var remaining = _inactivityTimeout - elapsed;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }

        public InactivityService(TimeSpan? inactivityTimeout = null, TimeSpan? gracePeriod = null)
        {
            _inactivityTimeout = inactivityTimeout ?? TimeSpan.FromMinutes(2);
            _gracePeriod = gracePeriod ?? TimeSpan.FromSeconds(5);
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;

            _checkTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(CHECK_INTERVAL_SECONDS)
            };
        }

        public void Start(Action onTimeout)
        {
            _onInactivityTimeout = onTimeout;
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;

            ActivityDetected -= OnActivity;
            ActivityDetected += OnActivity;

            _checkTimer.Tick -= CheckInactivity;
            _checkTimer.Tick += CheckInactivity;
            _checkTimer.Start();
            IsEnabled = true;
        }

        public void Stop()
        {
            if (!IsEnabled)
                return;

            IsEnabled = false;
            _checkTimer.Stop();
            _checkTimer.Tick -= CheckInactivity;
            ActivityDetected -= OnActivity;
            _inactivityStartTime = null;
        }

        public void ResetTimer()
        {
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;
        }

        private void OnActivity()
        {
            _lastActivity = DateTime.Now;

            if (_inactivityStartTime.HasValue)
            {
                _inactivityStartTime = null;
            }
        }

        private void CheckInactivity(object? sender, EventArgs e)
        {
            if (!IsEnabled)
            {
                Stop();
                return;
            }

            if (IsUserInactive)
            {
                if (!_inactivityStartTime.HasValue)
                {
                    _inactivityStartTime = DateTime.Now;
                }

                var inactiveDuration = DateTime.Now - _inactivityStartTime.Value;
                if (inactiveDuration >= _inactivityTimeout)
                {
                    var callback = _onInactivityTimeout;
                    Stop();
                    callback?.Invoke();
                }
            }
            else
            {
                _inactivityStartTime = null;
            }
        }

        public void Dispose()
        {
            Stop();
            _onInactivityTimeout = null;
            GC.SuppressFinalize(this);
        }
    }
}
