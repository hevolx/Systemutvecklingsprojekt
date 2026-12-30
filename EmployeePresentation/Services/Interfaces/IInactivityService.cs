using System;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.Services.Interfaces
{
	public interface IInactivityService : IDisposable
	{
		/// <summary>
		/// Anger om tjänsten är aktiverad
		/// </summary>
		bool IsEnabled { get; }

		/// <summary>
		/// Anger om användaren är inaktiv (grace period har passerats)
		/// </summary>
		bool IsUserInactive { get; }

		/// <summary>
		/// Tid sedan inaktivitet började (null om användaren är aktiv)
		/// </summary>
		TimeSpan? InactiveDuration { get; }

		/// <summary>
		/// Tid kvar innan automatisk utloggning (null om användaren är aktiv)
		/// </summary>
		TimeSpan? TimeUntilTimeout { get; }

		/// <summary>
		/// Startar övervakning av inaktivitet
		/// </summary>
		/// <param name="onTimeout">Callback som anropas vid timeout</param>
		void Start(Action onTimeout);

		/// <summary>
		/// Stoppar övervakning
		/// </summary>
		void Stop();

		/// <summary>
		/// Återställer inaktivitets-timern manuellt (används vid "Jag är här!"-knapp)
		/// </summary>
		void ResetTimer();
	}
}
