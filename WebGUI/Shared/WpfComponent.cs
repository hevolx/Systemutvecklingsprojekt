using Microsoft.AspNetCore.Components;

namespace WebGUI.Shared
{
    /// <summary>
    /// Basklass för alla vyer. Efter varje händelse (klick, inmatning) och när någon
    /// ViewModel ändras ritas vyn om, som när WPF uppdaterar sina bindningar.
    /// </summary>
    public abstract class WpfComponent : ComponentBase, IHandleEvent, IDisposable
    {
        protected override void OnInitialized()
        {
            UiRefresh.Requested += OnRefresh;
        }

        private void OnRefresh()
        {
            _ = InvokeAsync(StateHasChanged);
        }

        async Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg)
        {
            try
            {
                var task = callback.InvokeAsync(arg);
                UiRefresh.Request();
                await task;
            }
            catch (Exception ex)
            {
                // I WPF syns ett ohanterat fel i en kommandohanterare som en krasch;
                // här visas det i stället så att sidan fortsätter fungera
                Console.WriteLine(ex);
                System.Windows.MessageBox.Show(ex.Message, "Fel", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            UiRefresh.Request();
        }

        public virtual void Dispose()
        {
            UiRefresh.Requested -= OnRefresh;
        }
    }
}
