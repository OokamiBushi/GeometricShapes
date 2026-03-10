public class Circle : Figure, ICircle//класс для фигуры круга(наследуемый от класса Figure и интерфейса ICircle)
{
    public double Radius { get; set; }//свойство радиуса круга

    public void areaСalculation()//метод подсчета площади круга
    {
        double S = Math.PI * Math.Pow(Radius, 2);
        Console.WriteLine($"Площадь круга равна: {S}");
    }

    public Circle(double radius, string name = "Круг") : base(name)
    {
        Radius = radius;
    }
}