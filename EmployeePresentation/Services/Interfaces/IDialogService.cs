namespace EmployeePresentation.Services.Interfaces
{
	/// <summary>
	/// Interface för dialog-service
	/// Följer Dependency Inversion Principle - ViewModels beror på denna abstraktion
	/// </summary>
	public interface IDialogService
	{
		/// <summary>
		/// Event som triggas när en dialogs resultat är klart
		/// </summary>
		event EventHandler<DialogResultEventArgs>? DialogResultReady;

		/// <summary>
		/// Notifierar prenumeranter om att en dialog har stängts med ett resultat
		/// </summary>
		void NotifyDialogResult(bool? result);
	}

	/// <summary>
	/// Event args för dialog-resultat
	/// </summary>
	public class DialogResultEventArgs : EventArgs
	{
		public bool? Result { get; }

		public DialogResultEventArgs(bool? result)
		{
			Result = result;
		}
	}
}
