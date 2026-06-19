namespace SolidMatrix.ArtGrid.Models;

public class EnumDisplay<T> where T : Enum
{
    public T Value { get; }
    public string Name { get; }

    public EnumDisplay(T value, string name)
    {
        Value = value;
        Name = name;
    }
}