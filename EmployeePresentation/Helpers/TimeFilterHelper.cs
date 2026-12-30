using EmployeePresentation.Helpers;

namespace EmployeePresentation.Helpers
{
	/// <summary>
	/// Helper klass för att hantera tidsfilter i statistikvyer
	/// Innehåller affärslogik för att konvertera filter till datumintervall
	/// </summary>
	public static class TimeFilterHelper
	{
		/// <summary>
		/// Konverterar TimeFilter till datumintervall
		/// </summary>
		public static (DateOnly? StartDate, DateOnly? EndDate) GetDateRangeFromFilter(
			TimeFilter filter, 
			int? year = null, 
			int? month = null)
		{
			var today = DateOnly.FromDateTime(DateTime.Today);

			switch (filter)
			{
				case TimeFilter.Today:
					return (today, today);

				case TimeFilter.ThisWeek:
					var dayOfWeek = today.DayOfWeek;
					int daysToMonday = dayOfWeek == DayOfWeek.Sunday ? 6 : (int)dayOfWeek - 1;
					var thisMonday = today.AddDays(-daysToMonday);
					var thisSunday = thisMonday.AddDays(6);
					return (thisMonday, thisSunday);

				case TimeFilter.ThisMonth:
					var firstDayOfMonth = new DateOnly(today.Year, today.Month, 1);
					var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
					return (firstDayOfMonth, lastDayOfMonth);

				case TimeFilter.SpecificMonth:
					if (year.HasValue && month.HasValue)
					{
						var startDate = new DateOnly(year.Value, month.Value, 1);
						var endDate = startDate.AddMonths(1).AddDays(-1);
						return (startDate, endDate);
					}
					return (null, null);

				default:
					return (null, null);
			}
		}

		/// <summary>
		/// Fyller i saknade datum med 0-värden
		/// </summary>
		public static Dictionary<DateOnly, T> FillMissingDates<T>(
			Dictionary<DateOnly, T> data, 
			(DateOnly? StartDate, DateOnly? EndDate) dateRange)
		{
			if (!dateRange.StartDate.HasValue || !dateRange.EndDate.HasValue)
				return data;

			var result = new Dictionary<DateOnly, T>();
			var currentDate = dateRange.StartDate.Value;
			var defaultValue = typeof(T) == typeof(int) ? (T)(object)0 : (T)(object)0m;

			while (currentDate <= dateRange.EndDate.Value)
			{
				result[currentDate] = data.GetValueOrDefault(currentDate, defaultValue);
				currentDate = currentDate.AddDays(1);
			}

			return result;
		}

		/// <summary>
		/// Fyller i saknade timmar med 0-värden (öppettider 10-23)
		/// </summary>
		public static Dictionary<int, T> FillMissingHours<T>(Dictionary<int, T> data)
		{
			var result = new Dictionary<int, T>();
			var defaultValue = typeof(T) == typeof(int) ? (T)(object)0 : (T)(object)0m;

			for (int hour = 10; hour <= 23; hour++)
			{
				result[hour] = data.GetValueOrDefault(hour, defaultValue);
			}

			return result;
		}
	}
}
