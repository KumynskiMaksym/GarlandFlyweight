using GarlandFlyweight.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace GarlandFlyweight.Flyweight
{
    public sealed class BulbFlyweightFactory
    {
        private readonly ConcurrentDictionary<BulbTypeKey, IBulbFlyweight> _cache = new();

        public IBulbFlyweight Get(BulbTypeKey key)
        {
            return _cache.GetOrAdd(key, CreateFlyweight);
        }

        public int CreatedCount => _cache.Count;

        private static IBulbFlyweight CreateFlyweight(BulbTypeKey key)
        {
            return key switch
            {
                BulbTypeKey.WarmWhite => new BulbFlyweight("WarmWhite", Color.Goldenrod, 10),
                BulbTypeKey.ColdWhite => new BulbFlyweight("ColdWhite", Color.LightSkyBlue, 10),
                BulbTypeKey.Red => new BulbFlyweight("Red", Color.IndianRed, 10),
                BulbTypeKey.Green => new BulbFlyweight("Green", Color.MediumSeaGreen, 10),
                BulbTypeKey.Blue => new BulbFlyweight("Blue", Color.RoyalBlue, 10),
                BulbTypeKey.Yellow => new BulbFlyweight("Yellow", Color.Gold, 10),
                _ => new BulbFlyweight(key.ToString(), Color.Gray, 10)
            };
        }
    }
}
