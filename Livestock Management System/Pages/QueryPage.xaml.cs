using System.Text;
using SQLite;
using Livestock_Management_System;

namespace Livestock_Management_System.Pages
{
    public partial class QueryPage : ContentPage
    {
        private readonly string dbPath = Path.Combine(FileSystem.AppDataDirectory, "FarmData.db");

        public QueryPage()
        {
            InitializeComponent();
        }

        private void OnRunQueryClicked(object sender, EventArgs e)
        {
           
                if (!File.Exists(dbPath))
                {
                    resultLabel.Text = "Database file not found. Please restart the application.";
                    return;
                }

                var livestockType = livestockPicker.SelectedItem?.ToString() ?? "All";
                var colour = colorPicker.SelectedItem?.ToString() ?? "All";

                using var connection = new SQLiteConnection(dbPath);

                var results = new List<Animal>();

                if (livestockType == "All" || livestockType == "Cow")
                {
                    var cows = connection.Table<Cow>().ToList();
                    if (colour != "All")
                        cows = cows.Where(c => c.Colour == colour).ToList();
                    results.AddRange(cows);
                }

                if (livestockType == "All" || livestockType == "Sheep")
                {
                    var sheep = connection.Table<Sheep>().ToList();
                    if (colour != "All")
                        sheep = sheep.Where(s => s.Colour == colour).ToList();
                    results.AddRange(sheep);
                }

                if (results.Count == 0)
                {
                    resultLabel.Text = "No results found.";
                    return;
                }

                // Totals
                double totalWeight = 0, totalCost = 0, totalTax = 0, totalProfit = 0, totalMilk = 0, totalWool = 0;

                foreach (var item in results)
                {
                    totalWeight += item.Weight;
                    totalCost += item.Cost;
                    totalTax += item.Cost * 0.15;

                    if (item is Cow cow)
                    {
                        totalMilk += cow.Milk;
                        totalProfit += cow.Milk * 3 - cow.Cost;
                    }
                    else if (item is Sheep sheep)
                    {
                        totalWool += sheep.Wool;
                        totalProfit += sheep.Wool * 2 - sheep.Cost;
                    }
                }

                var sb = new StringBuilder();
                sb.AppendLine($"Results for {livestockType} ({colour}):");
                sb.AppendLine($"- Count: {results.Count}");
                sb.AppendLine($"- Average Weight: {totalWeight / results.Count:F2} kg");
                sb.AppendLine($"- Total Cost: ${totalCost:F2}");
                sb.AppendLine($"- Estimated Tax: ${totalTax:F2}");
                sb.AppendLine($"- Estimated Profit/Loss: ${totalProfit:F2}");
                sb.AppendLine($"- Total Milk: {totalMilk:F1} L");
                sb.AppendLine($"- Total Wool: {totalWool:F1} kg");

                resultLabel.Text = sb.ToString();
        }
            
        

        private void OnClearClicked(object sender, EventArgs e)
        {
            resultLabel.Text = "";
        }

        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///HomePage");
        }

    }
}
