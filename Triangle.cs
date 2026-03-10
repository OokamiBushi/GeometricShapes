using Microsoft.VisualBasic.FileIO;

public class Triangle : Figure, ITriangle//класс для фигуры треугольника(наследуемый от класса Figure и интерфейса ITriangle)
{
    private double _sideOne, _sideTwo, _sideThree;//поля сторон

    public double SideOne//свойство сторон
    {
        get => _sideOne;
        set
        {
            _sideOne = value;//присвоение значение полю

            if (_sideOne > 0 && _sideTwo > 0 && _sideThree > 0)//проверка на присвоение значение полю
            {//проверка на существование треугольника
                if (_sideOne + _sideTwo <= _sideThree ||
                    _sideOne + _sideThree <= _sideTwo ||
                    _sideTwo + _sideThree <= _sideOne)
                {
                    throw new ArgumentException("Треугольника с такими сторонами не существует.");
                }
            }
        }
    }

    public double SideTwo
    {
        get => _sideTwo;
        set
        {
            _sideTwo = value;//присвоение значение полю

            if (_sideOne > 0 && _sideTwo > 0 && _sideThree > 0)//проверка на присвоение значение полю
            {//проверка на существование треугольника
                if (_sideOne + _sideTwo <= _sideThree ||
                    _sideOne + _sideThree <= _sideTwo ||
                    _sideTwo + _sideThree <= _sideOne)
                {
                    throw new ArgumentException("Треугольника с такими сторонами не существует.");
                }
            }
        }
    }

    public double SideThree
    {
        get => _sideThree;
        set
        {
            _sideThree = value;//присвоение значение полю

            if (_sideOne > 0 && _sideTwo > 0 && _sideThree > 0)//проверка на присвоение значение полю
            {//проверка на существование треугольника
                if (_sideOne + _sideTwo <= _sideThree ||
                    _sideOne + _sideThree <= _sideTwo ||
                    _sideTwo + _sideThree <= _sideOne)
                {
                    throw new ArgumentException("Треугольника с такими сторонами не существует.");
                }
            }
        }
    }

    public void areaСalculation()//метод подсчета площади треугольника
    {
        double P = (_sideOne + _sideTwo + _sideThree) / 2;
        double S = Math.Sqrt(P * (P - _sideOne) * (P - _sideTwo) * (P - _sideThree));
        if (double.IsNaN(S))
        {
            Console.WriteLine("Попробуйте ввести значение сторон заново.");
        }//Дополнительная проверка на существование треугольника, через площадь
        else
        {
            Console.WriteLine($"Площадь треугольника равна: {S}");
        }
    }

    public Triangle(double sideOne, double sideTwo, double sideThree, string name = "Треугольник") : base(name)
    {
        SideOne = sideOne;
        SideTwo = sideTwo;
        SideThree = sideThree;
    }
}