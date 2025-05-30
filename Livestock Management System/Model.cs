namespace Livestock_Management_System;

public class Animal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public double Cost { get; set; }
    public double Weight { get; set; }
    public string? Colour { get; set; }
}
[Table("Cow")]
public class Cow : Animal
{
    public double Milk { get; set; }
}
[Table("Sheep")]
public class Sheep : Animal
{
    public double Wool { get; set; }
}
