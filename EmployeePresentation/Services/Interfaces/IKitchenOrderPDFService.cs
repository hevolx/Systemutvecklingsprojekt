using Entities.Model;

namespace EmployeePresentation.Services.Interfaces
{
 /// <summary>
    /// Interface för att generera PDF-bongar till köket
    /// Följer Interface Segregation Principle
    /// </summary>
    public interface IKitchenOrderPDFService
    {
    /// <summary>
        /// Genererar en bong-PDF för köket
        /// </summary>
        byte[] GenerateKitchenOrder(Order order, Booking booking);

        /// <summary>
        /// Sparar bong-PDF till disk och returnerar sökvägen
        /// </summary>
        string SaveKitchenOrderPDF(Order order, Booking booking);
    }
}
