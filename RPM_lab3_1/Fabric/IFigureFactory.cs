using RPM_lab3_2.Figure;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPM_lab3_2.Fabric
{
    public interface IFigureFactory
    {
        Circle CreateCircle();
        Square CreateSquare();
        Triangle CreateTriangle();
    }
}
