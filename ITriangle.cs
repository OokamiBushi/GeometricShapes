public interface ITriangle : IFigure//интерфейс для треугольника (наследник общего интерфейса IFigure)
{
    double SideOne { get; set; }//объявление свойства стороны
    double SideTwo { get; set; }//объявление свойства стороны
    double SideThree { get; set; }//объявление свойства стороны
}