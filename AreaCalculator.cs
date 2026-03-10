public class AreaCalculator//класс для вычисление площади фигуры, без знания типа фигуры на этапе компиляции
{
    public void CalculateArea(IFigure figure)//метод для единственного экземпляра
    {
        figure.areaСalculation();
    }

    public void CalculateArea(params IFigure[] figures)//метод для массива(нескольких фигур)
    {
        foreach (var item in figures)
        {
            item.areaСalculation();
        }
    }
}