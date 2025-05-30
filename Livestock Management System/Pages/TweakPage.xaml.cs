namespace Livestock_Management_System.Pages;

public partial class TweakPage : ContentPage
{
    private readonly MainViewModel vm;
    public TweakPage(MainViewModel vm)
	{
        InitializeComponent();
        BindingContext = vm;
        this.vm = vm;
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await pageContent.FadeTo(0, 200); // Fade out
        await Task.Delay(50);
        await Shell.Current.GoToAsync("///HomePage");
        pageContent.Opacity = 1;
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var current = e.CurrentSelection.FirstOrDefault() as Animal;
        if (current != null)
        {
            IdLabel.Text = current.Id.ToString();
            IdLabel.TextColor = Colors.White;
            AnimalColourPicker.SelectedItem = current.Colour;
            CostEntry.Text = current.Cost.ToString();
            WeightEntry.Text = current.Weight.ToString();

            if (current is Cow cow)
            {
                AnimalTypePicker.SelectedIndex = 0;
                MilkEntry.Text = cow.Milk.ToString();
                WoolEntry.Text = string.Empty;
            }
            else if (current is Sheep sheep)
            {
                AnimalTypePicker.SelectedIndex = 1;
                WoolEntry.Text = sheep.Wool.ToString();
                MilkEntry.Text = string.Empty;
            }
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        ClearFields();
    }

    private void OnInsertClicked(object sender, EventArgs e)
    {
        int added = 0;
        int newId = 0;
        bool valid = ValidateEntry();
        if (valid)
        {
            if (AnimalTypePicker.SelectedIndex == 0)
        {
            if (vm.QueryByAnimalType("Cow").LastOrDefault() is not null)
            {
                int prevID = vm.QueryByAnimalType("Cow").LastOrDefault().Id;
                Cow a = new()
                {
                    Cost = double.Parse(CostEntry.Text.Trim()),
                    Weight = double.Parse(WeightEntry.Text.Trim()),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Milk = double.Parse(MilkEntry.Text.Trim())
                };
                added += this.vm._database.InsertItem(a);
                if (added > 0)
                {
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
            else
            {
                Cow a = new()
                {
                    Cost = double.Parse(CostEntry.Text.Trim()),
                    Weight = double.Parse(WeightEntry.Text.Trim()),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Milk = double.Parse(MilkEntry.Text.Trim())
                };
                added += this.vm._database.InsertItem(a);
                if (added > 0)
                {
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
        }
        else if (AnimalTypePicker.SelectedIndex == 1)
        {
            if (vm.QueryByAnimalType("Sheep").LastOrDefault() is not null)
            {
                int prevID = vm.QueryByAnimalType("Sheep").LastOrDefault().Id;
                Sheep a = new()
                {
                    Cost = double.Parse(CostEntry.Text.Trim()),
                    Weight = double.Parse(WeightEntry.Text.Trim()),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Wool = double.Parse(WoolEntry.Text.Trim())
                };
                added += this.vm._database.InsertItem(a);
                if (added > 0)
                {
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
            else
            {
                Sheep a = new()
                {
                    Cost = double.Parse(CostEntry.Text.Trim()),
                    Weight = double.Parse(WeightEntry.Text.Trim()),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Wool = double.Parse(WoolEntry.Text.Trim())
                };
                added += this.vm._database.InsertItem(a);
                if (added > 0)
                {
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
        }
        if (added > 0)
        {
            DisplayAlert($"Added object", $"{AnimalTypePicker.SelectedItem} with ID: {newId} added", "OK");
            ClearFields();
        }
        else
        {
            DisplayAlert("Error", "Failed to add object, check fields", "OK");
        }
        }
    }

    private void OnUpdateClicked(object sender, EventArgs e)
    {
        int updated = 0;
        int newId = 0;
        bool valid = ValidateEntry();
        if (valid)
        {
            if (AnimalTypePicker.SelectedIndex == 0)
            {
                Cow a = new()
                {
                    Id = int.Parse(IdLabel.Text),
                    Cost = double.Parse(CostEntry.Text),
                    Weight = double.Parse(WeightEntry.Text),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Milk = double.Parse(MilkEntry.Text)
                };
                updated += this.vm._database.UpdateItem(a);
                if (updated > 0)
                {
                    Animal Old = vm.QueryById(a.Id);
                    this.vm.Animals.Remove(Old);
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
            else if (AnimalTypePicker.SelectedIndex == 1)
            {
                Sheep a = new()
                {
                    Id = int.Parse(IdLabel.Text),
                    Cost = double.Parse(CostEntry.Text),
                    Weight = double.Parse(WeightEntry.Text),
                    Colour = AnimalColourPicker.SelectedItem.ToString(),
                    Wool = double.Parse(WoolEntry.Text)
                };
                updated += this.vm._database.UpdateItem(a);
                if (updated > 0)
                {
                    Animal Old = vm.QueryById(a.Id);
                    this.vm.Animals.Remove(Old);
                    this.vm.Animals.Add(a);
                    newId = a.Id;
                }
            }
            if (updated > 0)
            {
                DisplayAlert($"Updated object", $"{AnimalTypePicker.SelectedItem} with ID: {newId} updated", "OK");
                ClearFields();
            }
            else
            {
                DisplayAlert("Error", "Failed to update object, check fields", "OK");
            }
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool valid = ValidateEntry();
        if (valid)
        {
            int deleted = 0;
            int deleteId = int.Parse(IdLabel.Text);
            Boolean confirm = await DisplayAlert("Confirm Deletion", $"Are you sure you want to delete the animal with ID: {deleteId}?", "Yes", "No");
            if (confirm)
            {
                if (AnimalTypePicker.SelectedIndex == 0)
                {
                    Cow a = new()
                    {
                        Id = int.Parse(IdLabel.Text),
                        Cost = double.Parse(CostEntry.Text),
                        Weight = double.Parse(WeightEntry.Text),
                        Colour = AnimalColourPicker.SelectedItem.ToString(),
                        Milk = double.Parse(MilkEntry.Text)
                    };
                    deleted += this.vm._database.DeleteItem(a);
                    if (deleted > 0)
                    {
                        Animal Old = vm.QueryById(a.Id);
                        this.vm.Animals.Remove(Old);
                    }
                }
                else if (AnimalTypePicker.SelectedIndex == 1)
                {
                    Sheep a = new()
                    {
                        Id = int.Parse(IdLabel.Text),
                        Cost = double.Parse(CostEntry.Text),
                        Weight = double.Parse(WeightEntry.Text),
                        Colour = AnimalColourPicker.SelectedItem.ToString(),
                        Wool = double.Parse(WoolEntry.Text)
                    };
                    deleted += this.vm._database.DeleteItem(a);
                    if (deleted > 0)
                    {
                        Animal Old = vm.QueryById(a.Id);
                        this.vm.Animals.Remove(Old);
                    }
                }
                if (deleted > 0)
                {
                    await DisplayAlert($"Deleted object", $"{AnimalTypePicker.SelectedItem} with ID: {deleteId} deleted", "OK");
                    ClearFields();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to delete object, check fields", "OK");
                }
            }
            else
            {
                await DisplayAlert("Deletion Cancelled", "Cancelled deletion of object", "OK");
            }
        }
    }
    // Method for clearing the entry fields
    private void ClearFields()
    {
        IdLabel.Text = "(Autofills)";
        IdLabel.TextColor = Colors.Grey;
        AnimalTypePicker.SelectedIndex = -1;
        CostEntry.Text = string.Empty;
        WeightEntry.Text = string.Empty;
        AnimalColourPicker.SelectedIndex = -1;
        MilkEntry.Text = string.Empty;
        WoolEntry.Text = string.Empty;
    }

    // Validation method
    private bool ValidateEntry()
    {
        bool valid = false;
        if (AnimalTypePicker.SelectedIndex != -1 && CostEntry.Text is not null && WeightEntry.Text is not null && AnimalColourPicker.SelectedIndex != -1)
        {
            if (double.TryParse(CostEntry.Text.Trim(), out double cost) && cost > 0)
            {
                if (double.TryParse(WeightEntry.Text.Trim(), out double weight) && weight > 0)
                {
                    if (AnimalTypePicker.SelectedIndex == 0)
                    {
                        if (AnimalColourPicker.SelectedIndex == 0 || AnimalColourPicker.SelectedIndex == 1)
                        {
                            if (MilkEntry.Text is not null)
                            {
                                if (double.TryParse(MilkEntry.Text.Trim(), out double milk) && milk > 0)
                                {
                                    valid = true;
                                }
                                else
                                {
                                    DisplayAlert("Error", "Please enter a valid milk value", "OK");
                                }
                            }
                            else
                            {
                                DisplayAlert("Error", "Please enter a milk value", "OK");
                            }
                        }
                        else
                        {
                            DisplayAlert("Error", "Cows can only be Red or Black", "OK");
                        }
                    }
                    if (AnimalTypePicker.SelectedIndex == 1)
                    {
                        if (AnimalColourPicker.SelectedIndex == 1 || AnimalColourPicker.SelectedIndex == 2)
                        {
                            if (WoolEntry.Text is not null)
                            {
                                if (double.TryParse(WoolEntry.Text.Trim(), out double wool) && wool > 0)
                                {
                                    valid = true;
                                }
                                else
                                {
                                    DisplayAlert("Error", "Please enter a valid wool value", "OK");
                                }
                            }
                            else
                            {
                                DisplayAlert("Error", "Please enter a wool value", "OK");
                            }
                        }
                        else
                        {
                            DisplayAlert("Error", "Sheep can only be Black or White", "OK");
                        }
                    }
                }
                else
                {
                    DisplayAlert("Error", "Please enter a valid weight", "OK");
                }
            }
            else
            {
                DisplayAlert("Error", "Please enter a valid cost", "OK");
            }
        }
        else
        {
            DisplayAlert("Error", "Please fill all appropriate fields", "OK");
        }
        return valid;
    }
}