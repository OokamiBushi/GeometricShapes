public class Figure//родительский класс
{
    public string Name { get; set; }//свойство имен фигур
    public Figure(string name)
    {
        Name = name;
    }
}