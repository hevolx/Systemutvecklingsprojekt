using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using System;
using System.Windows.Threading;

namespace EmployeePresentation.ViewModel
{
    /// <summary>
    /// Bas-ViewModel för alla autentiserade vyer (Waiter, Admin, RestaurantManager, etc.)
    /// Innehåller gemensam funktionalitet som inaktivitets-övervakning och utloggning
    /// </summary>
    public abstract partial class InactivityViewModel : NavigationViewModel, IDisposable
    {
        #region Services
        protected readonly IMessageService _messageService;
        protected readonly IInactivityService _inactivityService;
        private DispatcherTimer? _statusUpdateTimer;
        #endregion

        #region Inactivity Properties

        /// <summary>
        /// Status-text för inaktivitets-timer
        /// Exempel: "Aktiv session ✓" eller "⚠️ INAKTIV - Utloggning om 0:25"
        /// </summary>
        [ObservableProperty]
        private string inactivityStatus = string.Empty;

        /// <summary>
        /// Anger om varnings-banner ska visas (de sista 30 sekunderna)
        /// </summary>
        [ObservableProperty]
        private bool showInactivityWarning;

        #endregion

        #region Constructor

        /// <summary>
        /// Konstruktor för InactivityViewModel
        /// Startar automatiskt inaktivitets-övervakning
        /// </summary>
        /// <param name="navigationService">Navigation service (injected via DI)</param>
        /// <param name="messageService">Message service (injected via DI)</param>
        /// <param name="inactivityService">Inactivity service (injected via DI)</param>
        protected InactivityViewModel(
            INavigationService navigationService,
            IMessageService messageService,
            IInactivityService inactivityService)
            : base(navigationService)
        {
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
            _inactivityService = inactivityService ?? throw new ArgumentNullException(nameof(inactivityService));
            
            // Starta inaktivitets-övervakning automatiskt
            StartInactivityMonitoring();
        }

        #endregion

        #region Inactivity Monitoring

        /// <summary>
        /// Startar övervakning av användarinaktivitet
        /// Anropas automatiskt i konstruktorn
        /// </summary>
        private void StartInactivityMonitoring()
        {
            _inactivityService.Start(OnInactivityTimeout);
            
            // Uppdatera status-text varje sekund
            _statusUpdateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _statusUpdateTimer.Tick += (s, e) => UpdateInactivityStatus();
            _statusUpdateTimer.Start();
        }

        /// <summary>
        /// Uppdaterar inaktivitets-statustext baserat på användarens aktivitet
        /// </summary>
        private void UpdateInactivityStatus()
        {
            // Lägg till null-check för att undvika exceptions efter Dispose
            if (_inactivityService == null || !_inactivityService.IsEnabled)
            {
                InactivityStatus = string.Empty;
                ShowInactivityWarning = false;
                return;
            }

            var inactiveDuration = _inactivityService.InactiveDuration;
            
            if (!inactiveDuration.HasValue)
            {
                // Användaren är aktiv (inom grace period)
                InactivityStatus = "Aktiv session ✓";
                ShowInactivityWarning = false;
                return;
            }

            // Användaren är inaktiv - visa återstående tid
            var timeLeft = _inactivityService.TimeUntilTimeout;

            if (timeLeft.HasValue)
            {
                if (timeLeft.Value.TotalSeconds <= 30)
                {
                    // Visa varning de sista 30 sekunderna
                    ShowInactivityWarning = true;
                    InactivityStatus = $"⚠️ INAKTIV - Utloggning om {timeLeft.Value:mm\\:ss}";
                }
                else
                {
                    // Normal inaktivitetsstatus (ingen varning ännu)
                    ShowInactivityWarning = false;
                    InactivityStatus = $"Inaktiv i {timeLeft.Value:mm\\:ss}";
                }
            }
        }

        /// <summary>
        /// Anropas när inaktivitets-timeout uppnås (efter 2 minuter)
        /// Kan override:as av child-klasser för anpassad logik före utloggning
        /// </summary>
        protected virtual void OnInactivityTimeout()
        {
            LogOut();
        }

        /// <summary>
        /// Återställer inaktivitets-timern manuellt
        /// Används av "Jag är här!"-knappen
        /// </summary>
        [RelayCommand]
        private void ResetInactivityTimer()
        {
            _inactivityService.ResetTimer();
            ShowInactivityWarning = false;
        }

        #endregion

        #region Logout

        /// <summary>
        /// Loggar ut användaren och stoppar inaktivitets-övervakning
        /// Override:as vanligtvis av child-klasser för cleanup
        /// </summary>
        [RelayCommand]
        protected virtual void LogOut()
        {
            // Navigera till login
            // NavigationService.LogOut() kommer anropa Dispose() på alla ViewModels
            _navigationService.LogOut();
        }

        /// <summary>
        /// Stoppar inaktivitets-övervakning
        /// </summary>
        private void StopInactivityMonitoring()
        {
            _inactivityService?.Stop();
            _statusUpdateTimer?.Stop();
        }

        #endregion

        #region Dispose

        /// <summary>
        /// Rensar upp resurser när ViewModel förstörs
        /// Anropas automatiskt av NavigationService när fönster stängs
        /// </summary>
        public virtual void Dispose()
        {
            // Stoppa och avregistrera status-update timer
            if (_statusUpdateTimer != null)
            {
                _statusUpdateTimer.Stop();
                _statusUpdateTimer = null;
            }

            // Stoppa och dispose inactivity service
            _inactivityService?.Stop();
            _inactivityService?.Dispose();

            // Förhindra finalizer från att köras
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
