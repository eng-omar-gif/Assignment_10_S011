using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{


    // Q20: Generic Cache<TKey, TValue> with expiration support
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value { get; }
            public DateTime ExpirationTime { get; }

            public CacheItem(TValue value, DateTime expirationTime)
            {
                Value = value;
                ExpirationTime = expirationTime;
            }
        }

        private readonly Dictionary<TKey, CacheItem> items =
            new Dictionary<TKey, CacheItem>();

        public void Add(TKey key, TValue value, TimeSpan expiration)
        {
            if (expiration <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(expiration),
                    "Expiration must be greater than zero.");
            }

            DateTime expirationTime = DateTime.UtcNow.Add(expiration);
            items[key] = new CacheItem(value, expirationTime);
        }

        public TValue Get(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem? item))
                return default!;

            if (DateTime.UtcNow >= item.ExpirationTime)
            {
                items.Remove(key);
                return default!;
            }

            return item.Value;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem? item))
                return false;

            if (DateTime.UtcNow >= item.ExpirationTime)
            {
                items.Remove(key);
                return false;
            }

            return true;
        }
    }

}
