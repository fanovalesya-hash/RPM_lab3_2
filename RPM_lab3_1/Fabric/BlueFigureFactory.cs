using RPM_lab3_2.Figure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace RPM_lab3_2.Fabric
{
    public class BlueFigureFactory : IFigureFactory
    {
        public Circle CreateCircle() => new Circle { Color = Colors.Blue };
        public Square CreateSquare() => new Square { Color = Colors.Blue };
        public Triangle CreateTriangle() => new Triangle { Color = Colors.Blue };
    }
}
