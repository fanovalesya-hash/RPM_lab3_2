using RPM_lab3_2.Figure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace RPM_lab3_2.Fabric
{
    public class GreenFigureFactory : IFigureFactory
    {
        public Circle CreateCircle() => new Circle { Color = Colors.Green };
        public Square CreateSquare() => new Square { Color = Colors.Green };
        public Triangle CreateTriangle() => new Triangle { Color = Colors.Green };
    }
}
