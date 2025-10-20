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
            if (!IsEnabled)
                return; // Redan stoppad

            IsEnabled = false;

            // Stoppa och förstör timer HELT
            if (_checkTimer != null)
            {
                if (_checkTimer.IsEnabled)
                {
                    _checkTimer.Stop();
                }
                _checkTimer.Tick -= CheckInactivity;
                _checkTimer = null; // VIKTIGT: Sätt till null för att förhindra ytterligare användning
            }

            // Avregistrera input events
            try
            {
                if (InputManager.Current != null)
                {
                    InputManager.Current.PreProcessInput -= OnActivity;
                }
            }
            catch
            {
                // InputManager kan redan vara disposed vid applikations-shutdown
            }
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
            // FÖRSTA CHECK: Om timer är null, avsluta omedelbart (redan disposed)
            if (_checkTimer == null)
                return;

            // ANDRA CHECK: Upptäck om vi körs i WpfSurface.exe (Visual Studio Designer)
            // Detta förhindrar zombie-processer under debugging
            var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
            if (currentProcess.ProcessName.Contains("WpfSurface", StringComparison.OrdinalIgnoreCase))
            {
                System.Diagnostics.Debug.WriteLine("?? InactivityService detekterade WpfSurface.exe - Stoppar timer för att förhindra zombie-process");
                Stop();
                return;
            }

            // Säkerhetscheck - om service inte är enabled, stoppa
            if (!IsEnabled)
            {
                Stop();
                return;
            }

            // Extra säkerhetscheck - om Application håller på att stängas, stoppa
            if (Application.Current == null || Application.Current.Dispatcher.HasShutdownStarted)
            {
                Stop();
                return;
            }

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
                    // VIKTIGT: Spara callback INNAN vi stoppar (Stop() nollställer den)
                    var callback = _onInactivityTimeout;
                    Stop();
                    
                    // Extra säkerhet: Anropa INTE callback om vi körs i Designer-process
                    // (Detta är en redundant check, men säkrare)
                    if (currentProcess.ProcessName.Contains("WpfSurface", StringComparison.OrdinalIgnoreCase))
                    {
                        System.Diagnostics.Debug.WriteLine("?? Timeout nåddes men ignoreras - körs i WpfSurface.exe (Designer-process)");
                        return;
                    }
                    
                    // Anropa callback EFTER att ha stoppat timern
                    // Men bara om Application fortfarande finns
                    if (Application.Current != null && !Application.Current.Dispatcher.HasShutdownStarted)
                    {
                        callback?.Invoke();
                    }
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
        /// VIKTIGT: Måste helt förstöra timern för att förhindra zombie-processer
        /// </summary>
        public void Dispose()
        {
            // Stoppa service
            IsEnabled = false;

            // KRITISK: Stoppa och förstör timer HELT
            if (_checkTimer != null)
            {
                // Stoppa timer om den körs
                if (_checkTimer.IsEnabled)
                {
                    _checkTimer.Stop();
                }

                // Avregistrera event handler
                _checkTimer.Tick -= CheckInactivity;

                // VIKTIGT: Sätt till null för att släppa referensen
                _checkTimer = null;
            }

            // Avregistrera input events
            try
            {
                if (InputManager.Current != null)
                {
                    InputManager.Current.PreProcessInput -= OnActivity;
                }
            }
            catch
            {
                // InputManager kan redan vara disposed
            }

            // Nollställ alla callbacks och referenser
            _onInactivityTimeout = null;
            _inactivityStartTime = null;

            // Förhindra finalizer
            GC.SuppressFinalize(this);
       }
    }
}
