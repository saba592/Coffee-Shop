using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp14
{
    public class CoffeeShopService
    {
        private List<CartItem> cart = new List<CartItem>();

        public List<CartItem> GetCart()
        {
            return cart;
        }
        public List<Product> GetMenu()
        {
            return new List<Product>
            {
                new Product("Espresso", 300),
                new Product("Cappuccino", 450),
                new Product("Latte", 500),
                new Product("Mocha", 550)
            };
        }
        public decimal CalculatePrice(decimal basePrice, string size)
        {
            if (size == "Small")
                return basePrice;

            if (size == "Medium")
                return basePrice + 100;

            if (size == "Large")
                return basePrice + 200;

            return basePrice;
        }

        public void AddToCart(Product product, string size, int quantity)
        {
            decimal price = CalculatePrice(product.Price, size);

            CartItem item = new CartItem();

            item.CoffeeName = product.Name;
            item.Size = size;
            item.Quantity = quantity;
            item.Price = price;

            cart.Add(item);
        }

        public decimal CalculateSubtotal()
        {
            decimal subtotal = 0;

            foreach (CartItem item in cart)
            {
                subtotal += item.Total;
            }

            return subtotal;
        }

        public decimal CalculateTax()
        {
            return CalculateSubtotal() * 0.08m;
        }

        public decimal CalculateGrandTotal()
        {
            return CalculateSubtotal() + CalculateTax();
        }

        public void RemoveLastItem()
        {
            if (cart.Count > 0)
            {
                cart.RemoveAt(cart.Count - 1);
            }
        }

        public void ClearCart()
        {
            cart.Clear();
        }
    }
}