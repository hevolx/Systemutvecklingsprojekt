using System;
using System.Windows.Input;
using System.Windows.Threading;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att övervaka användaraktivitet och automatiskt logga ut vid inaktivitet
    /// Timern pausas när användaren är aktiv och räknar endast ned under inaktivitet
    /// Följer Single Responsibility Principle - hanterar endast inaktivitetslogik
    /// </summary>
    public class InactivityService : IDisposable
    {
        private readonly DispatcherTimer _checkTimer;
        private readonly TimeSpan _inactivityTimeout;
        private readonly TimeSpan _gracePeriod;
        private DateTime _lastActivity;
        private DateTime? _inactivityStartTime;
        private Action? _onInactivityTimeout;

        private const int CHECK_INTERVAL_SECONDS = 1; // Kollar varje sekund för noggrannhet

        /// <summary>
        /// Anger om tjänsten är aktiverad
        /// </summary>
        public bool IsEnabled { get; private set; }

        /// <summary>
        /// Anger om användaren är inaktiv (grace period har passerats)
        /// </summary>
        public bool IsUserInactive => (DateTime.Now - _lastActivity).TotalSeconds > _gracePeriod.TotalSeconds;

        /// <summary>
        /// Tid sedan inaktivitet började (null om användaren är aktiv)
        /// </summary>
        public TimeSpan? InactiveDuration => 
            _inactivityStartTime.HasValue 
                ? DateTime.Now - _inactivityStartTime.Value 
                : null;

        /// <summary>
        /// Tid kvar innan automatisk utloggning (null om användaren är aktiv)
        /// </summary>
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

        /// <summary>
        /// Skapar en ny InactivityService
        /// </summary>
        /// <param name="inactivityTimeout">Tid innan timeout (standard: 2 minuter)</param>
        /// <param name="gracePeriod">Tid innan användaren räknas som inaktiv (standard: 10 sekunder)</param>
        public InactivityService(TimeSpan? inactivityTimeout = null, TimeSpan? gracePeriod = null)
        {
            _inactivityTimeout = inactivityTimeout ?? TimeSpan.FromMinutes(2);
            _gracePeriod = gracePeriod ?? TimeSpan.FromSeconds(5);
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;

            // Skapa timer som kollar varje sekund
            _checkTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(CHECK_INTERVAL_SECONDS)
            };
            _checkTimer.Tick += CheckInactivity;
        }

        /// <summary>
        /// Startar övervakning av inaktivitet
        /// </summary>
        /// <param name="onTimeout">Callback som anropas vid timeout</param>
        public void Start(Action onTimeout)
        {
            _onInactivityTimeout = onTimeout;
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;
            
            // Lyssna på input-events
            InputManager.Current.PreProcessInput += OnActivity;
            
            // Starta timer
            _checkTimer.Start();
            IsEnabled = true;
        }

        /// <summary>
        /// Stoppar övervakning
        /// </summary>
        public void Stop()
        {
            _checkTimer.Stop();
            InputManager.Current.PreProcessInput -= OnActivity;
            _inactivityStartTime = null;
            IsEnabled = false;
        }

        /// <summary>
        /// Återställer inaktivitets-timern manuellt (används vid "Jag är här!"-knapp)
        /// </summary>
        public void ResetTimer()
        {
            _lastActivity = DateTime.Now;
            _inactivityStartTime = null;
        }

        /// <summary>
        /// Anropas vid användaraktivitet (mus, tangentbord, touch)
        /// </summary>
        private void OnActivity(object sender, PreProcessInputEventArgs e)
        {
            var inputEventArgs = e.StagingItem.Input;

            // Uppdatera endast för mus- och tangentbords-events
            if (inputEventArgs is MouseEventArgs || 
                inputEventArgs is KeyboardEventArgs || 
                inputEventArgs is TouchEventArgs)
            {
                _lastActivity = DateTime.Now;
                
                // Om användaren var inaktiv men nu är aktiv igen, återställ inaktivitets-start
                if (_inactivityStartTime.HasValue)
                {
                    _inactivityStartTime = null;
                }
            }
        }

        /// <summary>
        /// Kontrollerar inaktivitetsstatus och timeout
        /// </summary>
        private void CheckInactivity(object? sender, EventArgs e)
        {
            // Kolla om användaren har varit inaktiv längre än grace period
            if (IsUserInactive)
            {
                // Om detta är första gången användaren är inaktiv, starta nedräkningen
                if (!_inactivityStartTime.HasValue)
                {
                    _inactivityStartTime = DateTime.Now;
                }

                // Kolla om timeout har uppnåtts
                var inactiveDuration = DateTime.Now - _inactivityStartTime.Value;
                if (inactiveDuration >= _inactivityTimeout)
                {
                    Stop();
                    _onInactivityTimeout?.Invoke();
                }
            }
            else
            {
                // Användaren är aktiv, se till att inaktivitets-start är null
                _inactivityStartTime = null;
            }
        }

        /// <summary>
        /// Rensar upp resurser
        /// </summary>
        public void Dispose()
        {
            Stop();
            _checkTimer.Tick -= CheckInactivity;
        }
    }
}
