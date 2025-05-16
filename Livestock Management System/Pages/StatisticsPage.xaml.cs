using System;
using System.Linq;
using Livestock_Management_System;

namespace Livestock_Management_System.Pages;

public partial class StatisticsPage : ContentPage
{
    private readonly MainViewModel vm;

    private const double MilkPrice = 9.4;
    private const double WoolPrice = 6.2;
    private const double TaxPerKg = 0.02;

    public StatisticsPage(MainViewModel viewModel)
    {
        InitializeComponent();
        vm = viewModel;
        LoadStatistics();
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await pageContent.FadeTo(0, 200);
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///HomePage");
        pageContent.Opacity = 1;
    }

    private void LoadStatistics()
    {
        var allAnimals = vm.Animals;
        var cows = allAnimals.OfType<Cow>().ToList();
        var sheep = allAnimals.OfType<Sheep>().ToList();

        double dailyTax = allAnimals.Sum(a => a.Weight * TaxPerKg);
        double monthlyTax = dailyTax * 30;
        double dailyIncome = cows.Sum(c => c.Milk * MilkPrice) + sheep.Sum(s => s.Wool * WoolPrice);
        double totalCost = allAnimals.Sum(a => a.Cost);
        double dailyProfit = dailyIncome - totalCost - dailyTax;
        double averageWeight = allAnimals.Any() ? allAnimals.Average(a => a.Weight) : 0;

        double avgCowProfit = cows.Any() ? cows.Average(c => (c.Milk * MilkPrice) - c.Cost - (c.Weight * TaxPerKg)) : 0;
        double avgSheepProfit = sheep.Any() ? sheep.Average(s => (s.Wool * WoolPrice) - s.Cost - (s.Weight * TaxPerKg)) : 0;

        taxLabel.Text = $"30 days govt tax: ${monthlyTax:F2}";
        profitLabel.Text = $"Farm daily profit: ${dailyProfit:F2}";
        weightLabel.Text = $"Average weight of all livestocks: {averageWeight:F1} kg";
        cowProfitLabel.Text = $"On average, a single cow makes daily profit: ${avgCowProfit:F2}";
        sheepProfitLabel.Text = $"On average, a single sheep makes daily profit: ${avgSheepProfit:F2}";

        if (avgCowProfit > avgSheepProfit)
            conclusionLabel.Text = "Therefore, cows are more profitable than sheep.";
        else if (avgSheepProfit > avgCowProfit)
            conclusionLabel.Text = "Therefore, sheep are more profitable than cows.";
        else
            conclusionLabel.Text = "Both cows and sheep are equally profitable.";
    }

    private void OnClickeEstimateProfit(object sender, EventArgs e)
    {
        string selectedType = forecastPicker.SelectedItem?.ToString();
        string quantityText = quantityEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(selectedType))
        {
            forecastResultLabel.Text = "Please select a livestock type.";
            return;
        }

        if (!int.TryParse(quantityText, out int quantity) || quantity <= 0)
        {
            forecastResultLabel.Text = "Please enter a valid quantity.";
            return;
        }

        var cows = vm.Animals.OfType<Cow>().ToList();
        var sheep = vm.Animals.OfType<Sheep>().ToList();

        double avgCowProfit = cows.Any() ? cows.Average(c => (c.Milk * MilkPrice) - c.Cost - (c.Weight * TaxPerKg)) : 0;
        double avgSheepProfit = sheep.Any() ? sheep.Average(s => (s.Wool * WoolPrice) - s.Cost - (s.Weight * TaxPerKg)) : 0;

        double perAnimalProfit = selectedType == "Cow" ? avgCowProfit : avgSheepProfit;
        double totalProfit = perAnimalProfit * quantity;

        forecastResultLabel.Text = $"Estimated daily profit for {quantity} {selectedType}(s): ${totalProfit:F2}";
    }
}
