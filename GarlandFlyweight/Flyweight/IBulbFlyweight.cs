using System;
using System.Collections.Generic;
using System.Text;

namespace GarlandFlyweight.Flyweight
{
    public interface IBulbFlyweight
    {
        string Name { get; }
        Color BaseColor { get; }
        int Radius { get; }
        void Draw(Graphics g, Point center, bool isOn, float brightness);
    }
}
