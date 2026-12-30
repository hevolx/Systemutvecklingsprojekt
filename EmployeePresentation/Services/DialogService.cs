using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.Services
{
	/// <summary>
	/// Implementering av IDialogService
	/// Följer Singleton pattern - en enda instans delas mellan alla dialogs
	/// Följer Observer pattern - meddelar prenumeranter när dialog-resultat är klara
	/// </summary>
	public class DialogService : IDialogService
	{
		/// <summary>
		/// Event som triggas när en dialogs resultat är klart
		/// </summary>
		public event EventHandler<DialogResultEventArgs>? DialogResultReady;

		/// <summary>
		/// Notifierar prenumeranter om att en dialog har stängts med ett resultat
		/// </summary>
		public void NotifyDialogResult(bool? result)
		{
			DialogResultReady?.Invoke(this, new DialogResultEventArgs(result));
		}
	}
}
