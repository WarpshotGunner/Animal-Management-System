using static Microsoft.Maui.Controls.Device;

namespace Livestock_Management_System;

public class MainViewModel
{
    public ObservableCollection<Animal> Animals { get; set; } = [];
    public readonly Database _database = new();
    public List<string> AnimalTypes { get; set; } = ["Cow", "Sheep"];
    public List<string> AnimalColours { get; set; } = ["Red", "Black", "White"];

    public MainViewModel()
    {
        _database.ReadItems().ForEach(x => Animals.Add(x));
    }
    /* Sorting methods */
    public List<Animal> QueryByAnimalType(string type)
    {
        List<Animal> results = [.. Animals.Where(x => x.GetType().Name.Equals(type))];
        return results;
    }

    public Animal QueryById(int id)
    {
        List<Animal> find = [.. Animals.Where(x => x.Id == id)];
        Animal target = find.FirstOrDefault();
        return target;
    }
}
