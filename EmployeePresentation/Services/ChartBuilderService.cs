using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using EmployeePresentation.Services.Interfaces;

namespace EmployeePresentation.Services
{
    /// <summary>
    /// Service för att skapa OxyPlot-diagram
    /// Följer Single Responsibility (SOLID) - Ansvarar endast för diagram-skapande
    /// Separerar UI-logik från ViewModel
    /// </summary>
    public class ChartBuilderService : IChartBuilderService
    {
        // ==================== GRUNDLÄGGANDE DIAGRAM ====================

        /// <summary>
        /// Skapar en grundläggande PlotModel med standardinställningar
        /// </summary>
        public PlotModel CreateBasicPlotModel(string title, string yAxisTitle)
        {
            var model = new PlotModel
            {
                Title = title,
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            model.Axes.Add(new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Tid",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = yAxisTitle,
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            return model;
        }

        // ==================== TRENDANALYSDIAGRAM ====================

        /// <summary>
        /// Skapar trendanalysdiagram (Bokningar/Mat/Dryck per timme eller dag)
        /// </summary>
        public PlotModel CreateTrendChart(
            bool showPerHour,
            Dictionary<int, int>? bookingsData = null,
            Dictionary<int, int>? foodData = null,
            Dictionary<int, int>? drinkData = null,
            Dictionary<DateOnly, int>? bookingsPerDay = null,
            Dictionary<DateOnly, int>? foodPerDay = null,
            Dictionary<DateOnly, int>? drinkPerDay = null)
        {
            var plotModel = new PlotModel
            {
                Title = "Trendanalys",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            if (showPerHour)
            {
                AddHourlyTrendSeries(plotModel, bookingsData, foodData, drinkData);
            }
            else
            {
                AddDailyTrendSeries(plotModel, bookingsPerDay, foodPerDay, drinkPerDay);
            }

            return plotModel;
        }

        private void AddHourlyTrendSeries(
            PlotModel plotModel,
            Dictionary<int, int>? bookingsData,
            Dictionary<int, int>? foodData,
            Dictionary<int, int>? drinkData)
        {
            var hours = Enumerable.Range(10, 14).ToList();
            var labels = hours.Select(h => $"{h:D2}:00").ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Klockslag",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Antal",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            if (bookingsData != null)
            {
                var series = CreateLineSeries("Bokningar", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, bookingsData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (foodData != null)
            {
                var series = CreateLineSeries("Mat sålda", OxyColor.FromRgb(39, 174, 96), MarkerType.Square);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, foodData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (drinkData != null)
            {
                var series = CreateLineSeries("Dryck sålda", OxyColor.FromRgb(230, 126, 34), MarkerType.Diamond);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, drinkData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        private void AddDailyTrendSeries(
            PlotModel plotModel,
            Dictionary<DateOnly, int>? bookingsPerDay,
            Dictionary<DateOnly, int>? foodPerDay,
            Dictionary<DateOnly, int>? drinkPerDay)
        {
            var allDates = new HashSet<DateOnly>();
            if (bookingsPerDay != null) foreach (var date in bookingsPerDay.Keys) allDates.Add(date);
            if (foodPerDay != null) foreach (var date in foodPerDay.Keys) allDates.Add(date);
            if (drinkPerDay != null) foreach (var date in drinkPerDay.Keys) allDates.Add(date);

            if (!allDates.Any())
            {
                plotModel.Title = "Inga data för vald period";
                return;
            }

            var sortedDates = allDates.OrderBy(d => d).ToList();
            var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Datum",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Antal",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            if (bookingsPerDay != null)
            {
                var series = CreateLineSeries("Bokningar", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, bookingsPerDay.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (foodPerDay != null)
            {
                var series = CreateLineSeries("Mat sålda", OxyColor.FromRgb(39, 174, 96), MarkerType.Square);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, foodPerDay.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (drinkPerDay != null)
            {
                var series = CreateLineSeries("Dryck sålda", OxyColor.FromRgb(230, 126, 34), MarkerType.Diamond);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, drinkPerDay.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        // ==================== FÖRSÄLJNINGSÖVERSIKT ====================

        /// <summary>
        /// Skapar försäljningsöversiktsdiagram (Total försäljning i SEK)
        /// </summary>
        public PlotModel CreateSalesOverviewChart(
            bool showPerHour,
            Dictionary<int, decimal>? salesPerHour = null,
            Dictionary<DateOnly, decimal>? salesPerDay = null)
        {
            var plotModel = new PlotModel
            {
                Title = "Försäljningsöversikt",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            if (showPerHour && salesPerHour != null && salesPerHour.Any())
            {
                AddHourlySalesSeries(plotModel, salesPerHour);
            }
            else if (!showPerHour && salesPerDay != null && salesPerDay.Any())
            {
                AddDailySalesSeries(plotModel, salesPerDay);
            }
            else
            {
                plotModel.Title = "Inga försäljningsdata";
            }

            return plotModel;
        }

        private void AddHourlySalesSeries(PlotModel plotModel, Dictionary<int, decimal> salesPerHour)
        {
            var hours = Enumerable.Range(10, 14).ToList();
            var labels = hours.Select(h => $"{h:D2}:00").ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Klockslag",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Försäljning (SEK)",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Minimum = 0,
                StringFormat = "C0"
            });

            var series = CreateLineSeries("Total försäljning", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
            for (int i = 0; i < hours.Count; i++)
            {
                series.Points.Add(new DataPoint(i, (double)salesPerHour.GetValueOrDefault(hours[i], 0)));
            }
            plotModel.Series.Add(series);
        }

        private void AddDailySalesSeries(PlotModel plotModel, Dictionary<DateOnly, decimal> salesPerDay)
        {
            var dates = salesPerDay.Keys.OrderBy(d => d).ToList();
            var labels = dates.Select(d => d.ToString("dd MMM")).ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Datum",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Försäljning (SEK)",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Minimum = 0,
                StringFormat = "C0"
            });

            var series = CreateLineSeries("Total försäljning", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
            for (int i = 0; i < dates.Count; i++)
            {
                series.Points.Add(new DataPoint(i, (double)salesPerDay[dates[i]]));
            }
            plotModel.Series.Add(series);
        }

        // ==================== PRODUKTFÖRSÄLJNING ====================

        /// <summary>
        /// Skapar produktförsäljningsdiagram (Mat/Alkohol/Alkoholfritt)
        /// </summary>
        public PlotModel CreateProductSalesChart(
            bool showPerHour,
            Dictionary<int, decimal>? foodDataHour = null,
            Dictionary<int, decimal>? alcoholicDataHour = null,
            Dictionary<int, decimal>? nonAlcoholicDataHour = null,
            Dictionary<DateOnly, decimal>? foodDataDay = null,
            Dictionary<DateOnly, decimal>? alcoholicDataDay = null,
            Dictionary<DateOnly, decimal>? nonAlcoholicDataDay = null)
        {
            var plotModel = new PlotModel
            {
                Title = "Produktförsäljning",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            if (showPerHour)
            {
                AddHourlyProductSeries(plotModel, foodDataHour, alcoholicDataHour, nonAlcoholicDataHour);
            }
            else
            {
                AddDailyProductSeries(plotModel, foodDataDay, alcoholicDataDay, nonAlcoholicDataDay);
            }

            return plotModel;
        }

        private void AddHourlyProductSeries(
            PlotModel plotModel,
            Dictionary<int, decimal>? foodData,
            Dictionary<int, decimal>? alcoholicData,
            Dictionary<int, decimal>? nonAlcoholicData)
        {
            var hours = Enumerable.Range(10, 14).ToList();
            var labels = hours.Select(h => $"{h:D2}:00").ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Klockslag",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Försäljning (SEK)",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0,
                StringFormat = "C0"
            });

            if (foodData != null)
            {
                var series = CreateLineSeries("Mat", OxyColor.FromRgb(39, 174, 96), MarkerType.Circle);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)foodData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (alcoholicData != null)
            {
                var series = CreateLineSeries("Alkoholdryck", OxyColor.FromRgb(231, 76, 60), MarkerType.Square);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)alcoholicData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (nonAlcoholicData != null)
            {
                var series = CreateLineSeries("Alkoholfri dryck", OxyColor.FromRgb(52, 152, 219), MarkerType.Diamond);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)nonAlcoholicData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        private void AddDailyProductSeries(
            PlotModel plotModel,
            Dictionary<DateOnly, decimal>? foodData,
            Dictionary<DateOnly, decimal>? alcoholicData,
            Dictionary<DateOnly, decimal>? nonAlcoholicData)
        {
            var allDates = new HashSet<DateOnly>();
            if (foodData != null) foreach (var date in foodData.Keys) allDates.Add(date);
            if (alcoholicData != null) foreach (var date in alcoholicData.Keys) allDates.Add(date);
            if (nonAlcoholicData != null) foreach (var date in nonAlcoholicData.Keys) allDates.Add(date);

            if (!allDates.Any())
            {
                plotModel.Title = "Inga produktdata";
                return;
            }

            var sortedDates = allDates.OrderBy(d => d).ToList();
            var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Datum",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Försäljning (SEK)",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Minimum = 0,
                StringFormat = "C0"
            });

            if (foodData != null)
            {
                var series = CreateLineSeries("Mat", OxyColor.FromRgb(39, 174, 96), MarkerType.Circle);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)foodData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (alcoholicData != null)
            {
                var series = CreateLineSeries("Alkoholdryck", OxyColor.FromRgb(231, 76, 60), MarkerType.Square);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)alcoholicData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (nonAlcoholicData != null)
            {
                var series = CreateLineSeries("Alkoholfri dryck", OxyColor.FromRgb(52, 152, 219), MarkerType.Diamond);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, (double)nonAlcoholicData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        // ==================== BELÄGGNING ====================

        /// <summary>
        /// Skapar beläggningsdiagram (Bokningar/Bord/Gäster)
        /// </summary>
        public PlotModel CreateOccupancyChart(
            bool showPerHour,
            Dictionary<int, int>? bookingsHour = null,
            Dictionary<int, int>? tablesHour = null,
            Dictionary<int, int>? guestsHour = null,
            Dictionary<DateOnly, int>? bookingsDay = null,
            Dictionary<DateOnly, int>? tablesDay = null,
            Dictionary<DateOnly, int>? guestsDay = null)
        {
            var plotModel = new PlotModel
            {
                Title = "Beläggning",
                TitleFontSize = 18,
                Background = OxyColors.White,
                PlotAreaBorderColor = OxyColors.LightGray
            };

            if (showPerHour)
            {
                AddHourlyOccupancySeries(plotModel, bookingsHour, tablesHour, guestsHour);
            }
            else
            {
                AddDailyOccupancySeries(plotModel, bookingsDay, tablesDay, guestsDay);
            }

            return plotModel;
        }

        private void AddHourlyOccupancySeries(
            PlotModel plotModel,
            Dictionary<int, int>? bookingsData,
            Dictionary<int, int>? tablesData,
            Dictionary<int, int>? guestsData)
        {
            var hours = Enumerable.Range(10, 14).ToList();
            var labels = hours.Select(h => $"{h:D2}:00").ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Klockslag",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Antal",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            if (bookingsData != null)
            {
                var series = CreateLineSeries("Bokningar", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, bookingsData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (tablesData != null)
            {
                var series = CreateLineSeries("Bord", OxyColor.FromRgb(155, 89, 182), MarkerType.Square);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, tablesData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (guestsData != null)
            {
                var series = CreateLineSeries("Gäster", OxyColor.FromRgb(39, 174, 96), MarkerType.Diamond);
                for (int i = 0; i < hours.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, guestsData.GetValueOrDefault(hours[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        private void AddDailyOccupancySeries(
            PlotModel plotModel,
            Dictionary<DateOnly, int>? bookingsData,
            Dictionary<DateOnly, int>? tablesData,
            Dictionary<DateOnly, int>? guestsData)
        {
            var allDates = new HashSet<DateOnly>();
            if (bookingsData != null) foreach (var date in bookingsData.Keys) allDates.Add(date);
            if (tablesData != null) foreach (var date in tablesData.Keys) allDates.Add(date);
            if (guestsData != null) foreach (var date in guestsData.Keys) allDates.Add(date);

            if (!allDates.Any())
            {
                plotModel.Title = "Inga data för vald period";
                return;
            }

            var sortedDates = allDates.OrderBy(d => d).ToList();
            var labels = sortedDates.Select(d => d.ToString("dd MMM")).ToArray();

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Datum",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                Angle = -45
            };

            foreach (var label in labels)
            {
                categoryAxis.Labels.Add(label);
            }

            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Antal",
                TitleFontSize = 14,
                FontSize = 12,
                MajorGridlineStyle = LineStyle.Solid,
                MajorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                MinorGridlineStyle = LineStyle.Dot,
                MinorGridlineColor = OxyColor.FromRgb(250, 250, 250),
                Minimum = 0
            });

            if (bookingsData != null)
            {
                var series = CreateLineSeries("Bokningar", OxyColor.FromRgb(52, 152, 219), MarkerType.Circle);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, bookingsData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (tablesData != null)
            {
                var series = CreateLineSeries("Bord", OxyColor.FromRgb(155, 89, 182), MarkerType.Square);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, tablesData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }

            if (guestsData != null)
            {
                var series = CreateLineSeries("Gäster", OxyColor.FromRgb(39, 174, 96), MarkerType.Diamond);
                for (int i = 0; i < sortedDates.Count; i++)
                {
                    series.Points.Add(new DataPoint(i, guestsData.GetValueOrDefault(sortedDates[i], 0)));
                }
                plotModel.Series.Add(series);
            }
        }

        // ==================== HJÄLPMETODER ====================

        /// <summary>
        /// Skapar en standardiserad LineSeries
        /// </summary>
        private LineSeries CreateLineSeries(string title, OxyColor color, MarkerType markerType)
        {
            return new LineSeries
            {
                Title = title,
                Color = color,
                StrokeThickness = 3,
                MarkerType = markerType,
                MarkerSize = markerType == MarkerType.Diamond ? 7 : 6,
                MarkerFill = color,
                MarkerStroke = OxyColors.White,
                MarkerStrokeThickness = 2
            };
        }
    }
}
