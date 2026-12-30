using Microsoft.AspNetCore.Components;

namespace WebGUI.Shared
{
    /// <summary>
    /// Basklass för alla vyer. Efter varje händelse (klick, inmatning) och när någon
    /// ViewModel ändras ritas vyerna om, som när WPF uppdaterar sina bindningar.
    /// Omritningen startas från roten (Desktop), som ritar om alla öppna fönster och
    /// deras barn i en enda omgång; därför prenumererar inte varje vy själv.
    /// </summary>
    public abstract class WpfComponent : ComponentBase, IHandleEvent, IDisposable
    {
        async Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg)
        {
            try
            {
                var task = callback.InvokeAsync(arg);
                // Synkrona kommandon syns direkt; Request samlar ihop till en omritning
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
        }
    }
}
