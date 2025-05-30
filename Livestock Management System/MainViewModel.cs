namespace Livestock_Management_System;

public class MainViewModel
{
    public ObservableCollection<Animal> Animals { get; set; } = [];
    public readonly Database _database = new();
    public List<string> AnimalTypes { get; set; } = ["Cow", "Sheep"];
    public List<string> AnimalColours { get; set; } = ["Red", "Black", "White"];

    public MainViewModel()
    {
        foreach (var animal in _database.ReadItems())
        {
            try
            {
                if (IsValidAnimal(animal))
                {
                    Animals.Add(animal);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading animal ID={animal?.Id}: {ex.Message}");
            }
        }
    }
    /* validation method */
    private bool IsValidAnimal(Animal animal)
    {
        bool valid = false;
        if (animal.Id >= 0 && animal.Weight > 0 && animal.Cost >= 0 && animal.Colour == "Red" || animal.Colour == "White" || animal.Colour == "Black")
        {
            if (animal is Cow cow)
            {
                if (cow.Milk >= 0)
                {
                    valid = true;
                }
            }
            if (animal is Sheep sheep)
            {
                if (sheep.Wool >= 0)
                {
                    valid = true;
                }
            }
        }
        return valid;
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
