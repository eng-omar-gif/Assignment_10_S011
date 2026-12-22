using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    public class ProductRepository : IRepository<string>
    {
        private readonly Dictionary<int, string> products = new Dictionary<int, string>();

        public void Add(string item)
        {
            products[products.Count + 1] = item;
        }

        public string GetById(int id)
        {
            return products.TryGetValue(id, out string? product) ? product: default!;
        }

        public void Delete(int id)
        {
            products.Remove(id);
        }
    }
}
