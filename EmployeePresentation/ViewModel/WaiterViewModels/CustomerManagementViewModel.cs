using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EmployeePresentation.Services;
using EmployeePresentation.Services.Interfaces;
using Entities.Model;
using Entities.Model.Employees;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using static QuestPDF.Helpers.Colors;
using EmployeePresentation.Services.Interfaces; // Gör tillagd

namespace EmployeePresentation.ViewModel.WaiterViewModels
{
	public partial class CustomerManagementViewModel : NavigationViewModel
	{
		private readonly IDataLoaderService _dataLoaderService;
		private readonly IMessageService _messageService;
		private readonly ICustomerExportService _customerExportService;

		// Add this field to store the original customer being edited
		private Customer? _originalCustomer;

		// ------- Formfält (binds från XAML) -------
		[ObservableProperty]
		private string windowTitle;

		[ObservableProperty] 
		private string? customerFirstName;
		
		[ObservableProperty] 
		private string? customerLastName;
		
		[ObservableProperty] 
		private string? customerEmail;
		
		[ObservableProperty] 
		private string? customerPhoneNumber;
		
		[ObservableProperty] 
		private int customerRestaurantId;

		[ObservableProperty] 
		private ObservableCollection<Customer> customers = new();

		[ObservableProperty]
		private ObservableCollection<Region> regions = new();

		[ObservableProperty]
		private ObservableCollection<Restaurant> restaurants = new();

		[ObservableProperty]
		private Customer? selectedCustomer;

		[ObservableProperty]
		private Region? selectedRegion;

		[ObservableProperty]
		private Restaurant? selectedRestaurant;

		[ObservableProperty] 
		private string? statusText;

		[ObservableProperty]
		private string? searchText;

		[ObservableProperty]
		private string? stampCount;

		public CustomerManagementViewModel(
			INavigationService navigationService,
			IDataLoaderService dataLoaderService,
			IMessageService messageService)
			: base(navigationService)
		{
			_dataLoaderService = dataLoaderService;
			_messageService = messageService;
			_customerExportService = App.ServiceProvider.GetRequiredService<ICustomerExportService>();
			WindowTitle = "Kundregister";

			LoadInitialData();
		}

		#region "Initialization"
		public void LoadInitialData()
		{
			try
			{
				IEnumerable<Region> regionList = _dataLoaderService.GetAllRegions();
				Regions = new ObservableCollection<Region>(regionList);

				IEnumerable<Restaurant> restaurantList = _dataLoaderService.GetRestaurantsWithinRegion(null);
				Restaurants = new ObservableCollection<Restaurant>(restaurantList);

				// Använd den nya metoden som laddar Restaurant och Region automatiskt
				IEnumerable<Customer> customerList = _dataLoaderService.GetCustomersWithLoyaltyLevel();
				Customers = new ObservableCollection<Customer>(customerList);
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte ladda grunddata: {ex.Message}");
			}
		}

		/// <summary>
		/// Load customer data for editing
		/// </summary>
		public void LoadCustomerForEdit(int customerId)
		{
			try
			{
				_originalCustomer = _dataLoaderService.GetCustomerNoTracking(customerId);
				
				if (_originalCustomer != null)
				{
					CustomerFirstName = _originalCustomer.FirstName;
					CustomerLastName = _originalCustomer.LastName;
					CustomerEmail = _originalCustomer.Email;
					CustomerPhoneNumber = _originalCustomer.PhoneNumber;
					CustomerRestaurantId = _originalCustomer.RestaurantId;
				}
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte ladda kunddata: {ex.Message}");
			}
		}
		#endregion

		#region "Partial property changed"
		partial void OnSelectedRegionChanged(Region? value)
		{
			// Alltid ladda om restauranger när region ändras (oavsett om kund är vald)
			if (value != null)
			{
				ReloadRestaurantsForSelectedRegion();
			}
		}

		/// <summary>
		/// När en kund väljs i datagriden, fyll i formuläret automatiskt
		/// Restaurant och Region laddas automatiskt från repository
		/// </summary>
		partial void OnSelectedCustomerChanged(Customer? value)
		{
			if (value != null)
			{
				_originalCustomer = value;
				CustomerFirstName = value.FirstName;
				CustomerLastName = value.LastName;
				CustomerEmail = value.Email;
				CustomerPhoneNumber = value.PhoneNumber;
				
				// Sätt region och restaurang baserat på kundens RestaurantId
				if (value.RestaurantId > 0)
				{
					// Hitta restaurangen baserat på RestaurantId
					var restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == value.RestaurantId);
					
					// Om restaurangen inte finns i listan, ladda om alla restauranger först
					if (restaurant == null)
					{
						var allRestaurants = _dataLoaderService.GetRestaurantsWithinRegion(null);
						Restaurants.Clear();
						foreach (var r in allRestaurants)
							Restaurants.Add(r);
						
						restaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == value.RestaurantId);
					}
					
					if (restaurant != null)
					{
						// Temporärt blockera OnSelectedRegionChanged från att köra ReloadRestaurantsForSelectedRegion
						var targetRegion = Regions.FirstOrDefault(reg => reg.RegionId == restaurant.RegionId);
						
						// Sätt region (detta kommer trigga OnSelectedRegionChanged och ladda om restauranger)
						if (targetRegion != null && targetRegion != SelectedRegion)
						{
							SelectedRegion = targetRegion;
						}
						
						// Sätt sedan restaurang (efter att rätt regions restauranger är laddade)
						// Hitta restaurangen igen i den uppdaterade listan
						var updatedRestaurant = Restaurants.FirstOrDefault(r => r.RestaurantId == value.RestaurantId);
						if (updatedRestaurant != null)
						{
							SelectedRestaurant = updatedRestaurant;
						}
					}
				}
			}
			else
			{
				// Om ingen kund är vald, rensa formuläret
				_originalCustomer = null;
			}
		}

		/// <summary>
		/// När en restaurang väljas, sätt automatiskt dess region
		/// </summary>
		partial void OnSelectedRestaurantChanged(Restaurant? value)
		{
			if (value != null)
			{
				// Automatiskt sätt region baserat på restaurangens region
				var region = Regions.FirstOrDefault(r => r.RegionId == value.RegionId);
				if (region != null && region != SelectedRegion)
				{
					SelectedRegion = region;
				}
			}
		}
		#endregion

		#region "Restaurant reload"
		private void ReloadRestaurantsForSelectedRegion()
		{
			int? regionId = SelectedRegion?.RegionId;

			var list = _dataLoaderService.GetRestaurantsWithinRegion(regionId);
			// Behåll nuvarande vald restaurang-id för återställning
			int? previousRestaurantId = SelectedRestaurant?.RestaurantId;

			Restaurants.Clear();
			foreach (var r in list)
				Restaurants.Add(r);

			// Om tidigare vald restaurang inte längre finns -> välj första om finns
			if (previousRestaurantId.HasValue)
			{
				Restaurant? match = null;
				foreach (var r in Restaurants)
				{
					if (r.RestaurantId == previousRestaurantId.Value)
					{
						match = r;
						break;
					}
				}
				SelectedRestaurant = match ?? (Restaurants.Count > 0 ? Restaurants[0] : null);
			}
			else
			{
				SelectedRestaurant = Restaurants.Count > 0 ? Restaurants[0] : null;
			}
		}
		#endregion

		#region "Email validering"
		/// <summary>
		/// Validerar att e-postadressen är giltig
		/// </summary>
		private bool IsValidEmail(string? email)
		{
			if (string.IsNullOrWhiteSpace(email))
				return true;

			int atIndex = email.IndexOf('@');
			if (atIndex <= 0)
				return false;

			string domain = email.Substring(atIndex + 1);
			if (!domain.Contains('.'))
				return false;

			// Kontrollera att domänen inte börjar eller slutar med en punkt
			if (domain.StartsWith('.') || domain.EndsWith('.'))
				return false;

			return true;
		}
		#endregion

		// ------- Kommandon -------
		[RelayCommand]
		private void CreateCustomer()
		{
			#region "Validering"
			string? cleanedPhoneNumber = CustomerPhoneNumber?.Replace(" ", "").Replace("-", "");
			bool isLoyaltyMember = !string.IsNullOrWhiteSpace(CustomerEmail);
			Customer.Loyalty loyaltyLevel;
			if (isLoyaltyMember == true)
			{
				loyaltyLevel = Customer.Loyalty.Bronze;
			}
			else
			{
				loyaltyLevel = Customer.Loyalty.None;
			}
			if (string.IsNullOrWhiteSpace(cleanedPhoneNumber) || cleanedPhoneNumber.Length >= 11)
			{
				_messageService.ShowErrorMessage("Telefonnummer måste anges och vara max 11 tecken.");
				return;
			}

			if (string.IsNullOrWhiteSpace(CustomerFirstName))
			{
				_messageService.ShowErrorMessage("Förnamn måste anges.");
				return;
			}

			if (string.IsNullOrWhiteSpace(CustomerLastName))
			{
				_messageService.ShowErrorMessage("Efternamn måste anges.");
				return;
			}

			if (SelectedRestaurant == null)
			{
				_messageService.ShowErrorMessage("Välj en restaurang.");
				return;
			}

			// Validera e-postformat
			if (!IsValidEmail(CustomerEmail))
			{
				_messageService.ShowErrorMessage("Ogiltig e-postadress (t.ex. namn@example.com)");
				return;
			}

			// Kontrollera om kund med telefonnummer redan finns
			var existingCustomer = _dataLoaderService.FindCustomerByPhoneNumber(cleanedPhoneNumber);
			if (existingCustomer != null)
			{
				_messageService.ShowErrorMessage("En kund med detta telefonnummer finns redan");
				return;
			}

			// Kontrollera om kund med e-post redan finns (om e-post anges)
			if (!string.IsNullOrWhiteSpace(CustomerEmail))
			{
				var existingEmailCustomer = _dataLoaderService.FindCustomerByEmail(CustomerEmail);
				if (existingEmailCustomer != null)
				{
					_messageService.ShowErrorMessage("En kund med denna e-postadress finns redan");
					return;
				}
			}
			#endregion
			
			try
			{
				Customer newCustomer = new Customer
				{
					FirstName = CustomerFirstName,
					LastName = CustomerLastName,
					PhoneNumber = cleanedPhoneNumber,
					Email = CustomerEmail,
					RestaurantId = SelectedRestaurant.RestaurantId,
					LoyaltyPoints = isLoyaltyMember ? 0 : -1, // Nya kunder börjar på 0 eller -1 poäng
					IsLoyaltyMember = isLoyaltyMember,
				};

				// Sätt LoyaltyLevel baserat på beräknad nivå
				newCustomer.LoyaltyLevel = newCustomer.CalculateLoyaltyLevel();

				_dataLoaderService.CreateCustomer(newCustomer); // Använder LoggingHelper
				
				// Ladda om kundlistan för att visa den nya kunden
				RefreshCustomerList();
				
				// VIKTIGT: Välj den nyskapade kunden för att visa den i formuläret
				SelectedCustomer = Customers.FirstOrDefault(c => 
					c.FirstName == newCustomer.FirstName && 
					c.LastName == newCustomer.LastName && 
					c.PhoneNumber == cleanedPhoneNumber);

				// Rensa formuläret
				ClearForm();
				
				_messageService.ShowSuccessMessage($"Skapade medlem {newCustomer.FullName}.");
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte skapa medlem: {ex.Message}");
			}
		}

		[RelayCommand]
		private void UpdateCustomer()
		{
			string cleanedPhoneNumber = CustomerPhoneNumber?.Replace(" ", "").Replace("-", "");
			bool isLoyaltyMember = !string.IsNullOrWhiteSpace(CustomerEmail);
			Customer.Loyalty loyaltyLevel;
			if (isLoyaltyMember == true)
			{
				loyaltyLevel = Customer.Loyalty.Bronze;
			}
			else
			{
				loyaltyLevel = Customer.Loyalty.None;
			}
			
			if (_originalCustomer == null || SelectedCustomer == null)
			{
				_messageService.ShowErrorMessage("Välj en kund från listan för att uppdatera.");
				return;
			}

			if (string.IsNullOrWhiteSpace(cleanedPhoneNumber) || cleanedPhoneNumber.Length >= 11)
			{
				_messageService.ShowErrorMessage("Telefonnummer måste anges och vara max 11 tecken.");
				return;
			}

			if (string.IsNullOrWhiteSpace(CustomerFirstName))
			{
				_messageService.ShowErrorMessage("Förnamn måste anges.");
				return;
			}

			if (string.IsNullOrWhiteSpace(CustomerLastName))
			{
				_messageService.ShowErrorMessage("Efternamn måste anges.");
				return;
			}

			if (SelectedRestaurant == null)
			{
				_messageService.ShowErrorMessage("Välj en restaurang.");
				return;
			}

			// Validera e-postformat
			if (!IsValidEmail(CustomerEmail))
			{
				_messageService.ShowErrorMessage("Ogiltig e-postadress (t.ex. namn@example.com)");
				return;
			}

			// Kontrollera om NÅGON ANNAN kund med samma telefonnummer redan finns
			if (CustomerPhoneNumber != _originalCustomer.PhoneNumber)
			{
				var existingCustomer = _dataLoaderService.FindCustomerByPhoneNumber(cleanedPhoneNumber);
				if (existingCustomer != null && existingCustomer.CustomerId != _originalCustomer.CustomerId)
				{
					_messageService.ShowErrorMessage("En annan kund med detta telefonnummer finns redan");
					return;
				}
			}

			// Kontrollera om kund med e-post redan finns
			if (!string.IsNullOrWhiteSpace(CustomerEmail) && CustomerEmail != _originalCustomer.Email)
			{
				var existingEmailCustomer = _dataLoaderService.FindCustomerByEmail(CustomerEmail);
				if (existingEmailCustomer != null && existingEmailCustomer.CustomerId != _originalCustomer.CustomerId)
				{
					_messageService.ShowErrorMessage("En annan kund med denna e-postadress finns redan");
					return;
				}
			}

			try
			{
				// Spara kundens fullständiga namn FÖR uppdatering för att använda i success-meddelandet
				string customerFullName = $"{CustomerFirstName} {CustomerLastName}";
				int originalCustomerId = _originalCustomer.CustomerId; // VIKTIGT: Spara ID innan uppdatering

				// Uppdatera kundfält
				_originalCustomer.FirstName = CustomerFirstName;
				_originalCustomer.LastName = CustomerLastName;
				_originalCustomer.PhoneNumber = cleanedPhoneNumber;
				_originalCustomer.Email = string.IsNullOrWhiteSpace(CustomerEmail) ? null : CustomerEmail;
				_originalCustomer.RestaurantId = SelectedRestaurant.RestaurantId;
				_originalCustomer.IsLoyaltyMember = isLoyaltyMember;
				
				// Uppdatera LoyaltyPoints baserat på om e-post finns
				if (!isLoyaltyMember)
				{
					_originalCustomer.LoyaltyPoints = -1;
				}
				// Annars behåller kunden sitt nuvarande poäng

				// Sätt LoyaltyLevel baserat på beräknad nivå
				_originalCustomer.LoyaltyLevel = _originalCustomer.CalculateLoyaltyLevel();

				// Spara kundändringar
				_dataLoaderService.UpdateCustomer(_originalCustomer); // Använder LoggingHelper

				// Ladda om kundlistan för att visa uppdaterade data
				RefreshCustomerList();

				// VIKTIGT: Hitta den uppdaterade kunden från den nya listan istället för att använda den gamla referensen
				var updatedCustomerFromList = Customers.FirstOrDefault(c => c.CustomerId == originalCustomerId);
				if (updatedCustomerFromList != null)
				{
					SelectedCustomer = updatedCustomerFromList;
					_originalCustomer = updatedCustomerFromList;
				}
				else
				{
					SelectedCustomer = _originalCustomer; // Fallback - use old reference
				}

				var customerService = App.ServiceProvider.GetRequiredService<ICustomerService>();
				
				customerService.NotifyCustomerUpdated(_originalCustomer);
				// Använd det sparade namnet för success-meddelandet
				_messageService.ShowSuccessMessage($"Uppdaterade medlem {customerFullName}.");
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Ett fel uppstod vid uppdatering: {ex.Message}");
			}
		}

		/// <summary>
		/// GDPR-kompatibel borttagning av kund
		/// Anonymiserar personuppgifter men behåller bokningshistorik för bokföring
		/// Följer både GDPR Art. 17 (rätten att bli glömd) och Bokföringslagen
		/// </summary>
		[RelayCommand]
		private void RemoveCustomer()
		{
			if (SelectedCustomer is null) 
			{ 
				_messageService.ShowErrorMessage("Välj en kund från listan för att ta bort.");
				return; 
			}

       // Visa bekräftelsedialog innan borttagning
   var result = _messageService.ShowConfirmationMessage(
      $"Är du säker på att du vill ta bort kunden '{SelectedCustomer.FullName}'?\n\n" +
       "Kundens personuppgifter kommer att anonymiseras enligt GDPR.",
   "Bekräfta borttagning av kund");

       // Avbryt om användaren klickade Nej
  if (result != MessageBoxResult.Yes)
    {
  return;
 }

   try
			{
				string customerName = SelectedCustomer.FullName;
				int customerIdToRemove = SelectedCustomer.CustomerId; // Spara ID för senare referens

				if (SelectedCustomer == null)
					return;

				// GDPR: Anonymisera personuppgifter istället för hard delete
				SelectedCustomer.FirstName = "RADERAD";
				SelectedCustomer.LastName = "KUND";
				SelectedCustomer.Email = null;
				SelectedCustomer.PhoneNumber = "00000000000";
				SelectedCustomer.IsLoyaltyMember = false;
				SelectedCustomer.LoyaltyLevel = Customer.Loyalty.None;

				// Uppdatera kunden med anonymiserad data
				_dataLoaderService.RemoveCustomer(SelectedCustomer); // Använder LoggingHelper

				System.Diagnostics.Debug.WriteLine($"After RemoveCustomer in DataLoaderService");

				var anonymizedCustomer = _dataLoaderService.GetCustomerNoTracking(customerIdToRemove);

				var customerService = App.ServiceProvider.GetRequiredService<ICustomerService>();
				customerService.NotifyCustomerUpdated(anonymizedCustomer);

				// Ladda om kundlistan (visar bara lojalitetsmedlemmar)
				RefreshCustomerList();

				// VIKTIGT: Rensa formuläret och avmarkera kund
				SelectedCustomer = null;
				
				// Rensa formuläret
				ClearForm();

				_messageService.ShowSuccessMessage($"Kunden '{customerName}' har anonymiserats enligt GDPR.");
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte ta bort kund: {ex.Message}");
			}
		}

		#region "Helper Methods"
		/// <summary>
		/// Laddar om kundlistan från databasen
		/// </summary>
		private void RefreshCustomerList()
		{
			try
			{
				var customerList = _dataLoaderService.GetCustomersWithLoyaltyLevel();
				Customers.Clear();
				foreach (var customer in customerList)
				{
					Customers.Add(customer);
				}
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte uppdatera kundlistan: {ex.Message}");
			}
		}

		/// <summary>
		/// Rensar formulärfälten
		/// </summary>
		private void ClearForm()
		{
			CustomerFirstName = string.Empty;
			CustomerLastName = string.Empty;
			CustomerEmail = string.Empty;
			CustomerPhoneNumber = string.Empty;
			SelectedCustomer = null;
			SelectedRestaurant = null;
			SelectedRegion = null;
			_originalCustomer = null;
			StatusText = string.Empty;
			StampCount = string.Empty;
		}
		#endregion

		#region "Search Commands"
		/// <summary>
		/// Söker efter kunder baserat på telefonnummer eller e-postadress
		/// Använder den nya SearchCustomers-metoden som inkluderar Restaurant och Region
		/// </summary>
		[RelayCommand]
		private void SearchCustomers()
		{
			if (string.IsNullOrWhiteSpace(SearchText))
			{
				// Om sökfältet är tomt, visa alla kunder
				RefreshCustomerList();
				StatusText = string.Empty;
				return;
			}

			try
			{
				// Använd den nya sökmetoden från repository
				var searchResults = _dataLoaderService.SearchCustomers(SearchText);
				
				Customers.Clear();
				foreach (var customer in searchResults)
				{
					Customers.Add(customer);
				}

				StatusText = $"Hittade {Customers.Count} kund(er) som matchar '{SearchText}'";
				
				if (Customers.Count == 0)
				{
					_messageService.ShowErrorMessage($"Inga kunder hittades för '{SearchText}'");
				}
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Sökningen misslyckades: {ex.Message}");
			}
		}

		/// <summary>
		/// Rensar sökningen och visar alla kunder igen
		/// </summary>
		[RelayCommand]
		private void ClearSearch()
		{
			SearchText = string.Empty;
			RefreshCustomerList();
			StatusText = string.Empty;
		}
		#endregion

		#region "Export Commands"
		/// <summary>
		/// Exporterar alla lojalitetsmedlemmar till CSV-fil för marknadsavdelningen
		/// GDPR-kompatibel: Endast kunder med e-post exporteras (lojalitetsmedlemmar)
		/// </summary>
		[RelayCommand]
		private void ExportCustomersToCSV()
		{
			try
			{
				// Exportera alla nuvarande kunder (filtrerade eller alla)
				var csvContent = _customerExportService.ExportCustomersToCSV(Customers);
				
				if (string.IsNullOrWhiteSpace(csvContent) || csvContent.Split('\n').Length <= 2)
				{
					_messageService.ShowInformationMessage(
						"Det finns inga lojalitetsmedlemmar med e-post att exportera.",
						"Ingen data");
					return;
				}

				var filePath = _customerExportService.SaveCustomerExportFile(csvContent);
				
				_messageService.ShowInformationMessage(
					$"E-postlista exporterad!\n\nFilen sparades på:\n{filePath}",
					"Export lyckad");

				StatusText = $"Exporterade {Customers.Count} kund(er) till CSV";
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte exportera kundlista: {ex.Message}");
			}
		}
		#endregion

		#region "Redeem Commands"
		/// <summary>
		/// Löser in gamla stämpelkort genom att lägga till 10 poäng per stämpel
		/// Följer kravet från checklistans punkt "Om en kund har ett gammalt stämpelkort med stämplar på skall dessa gå att mata in i systemet manuellt. Man får 10 poäng för varje stämpel på de gamla korten."
		/// </summary>
		[RelayCommand]
		private void RedeemStampCard()
		{
			if (SelectedCustomer == null)
			{
				// Försök att använda _originalCustomer som fallback
				if (_originalCustomer == null)
				{
					_messageService.ShowErrorMessage("Välj en kund från listan för att lösa in stämpelkort.");
					return;
				}

				// Uppdatera SelectedCustomer från _originalCustomer
				SelectedCustomer = _originalCustomer;
			}

			if (string.IsNullOrWhiteSpace(StampCount))
			{
				_messageService.ShowErrorMessage("Ange antal stämplar på det gamla kortet.");
				return;
			}

			if (!int.TryParse(StampCount, out int stampCount) || stampCount <= 0)
			{
				_messageService.ShowErrorMessage("Antal stämplar måste vara ett positivt heltal.");
				return;
			}

			try
			{
				// Spara kundens ID för att kunna hitta den igen senare
				int customerIdToFind = SelectedCustomer.CustomerId;
				string customerFullName = SelectedCustomer.FullName;

				// 10 poäng per stämpel enligt kravspecifikation
				int pointsToAdd = stampCount * 10;

				// Lägg till poängen i databasen
				_dataLoaderService.AddLoyaltyPoints(SelectedCustomer.CustomerId, pointsToAdd);

				// Uppdatera kundlistan från databasen (detta hämtar det nya värdet från DB)
				RefreshCustomerList();

				// VIKTIGT: Hitta och välj kunden igen från den uppdaterade listan
				var updatedCustomer = Customers.FirstOrDefault(c => c.CustomerId == customerIdToFind);
				if (updatedCustomer != null)
				{
					SelectedCustomer = updatedCustomer;
					_originalCustomer = updatedCustomer;
					
					// Uppdatera formulärfälten för att visa nya poäng
					CustomerFirstName = updatedCustomer.FirstName;
					CustomerLastName = updatedCustomer.LastName;
					CustomerPhoneNumber = updatedCustomer.PhoneNumber;
					CustomerEmail = updatedCustomer.Email;
				}

				_messageService.ShowSuccessMessage(
					$"Löste in {stampCount} stämpel(ar) för {customerFullName}.\n" +
					$"Lade till {pointsToAdd} poäng.\n" +
					$"Totalt poäng: {SelectedCustomer?.LoyaltyPoints}, Nivå: {SelectedCustomer?.LoyaltyLevel}");

				StatusText = $"Löst in stämpelkort: {stampCount} stämplar = {pointsToAdd} poäng för {customerFullName}";

				// Rensa stämpelkort-fältet
				StampCount = string.Empty;
			}
			catch (Exception ex)
			{
				_messageService.ShowErrorMessage($"Kunde inte lösa in stämpelkort: {ex.Message}");
			}
		}
		#endregion
	}
}