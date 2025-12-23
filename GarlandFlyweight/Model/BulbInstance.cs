using GarlandFlyweight.Flyweight;
using System;
using System.Collections.Generic;
using System.Text;

namespace GarlandFlyweight.Model
{
    public sealed class BulbInstance
    {
        public IBulbFlyweight Flyweight { get; }
        public Point Center { get; set; }
        public bool IsOn { get; set; }
        public float Brightness { get; set; }

        public BulbInstance(IBulbFlyweight flyweight, Point center)
        {
            Flyweight = flyweight;
            Center = center;
            IsOn = true;
            Brightness = 1.0f;
        }
    }
}
