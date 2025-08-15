using System;
using System.Collections.Generic;

namespace WareHouseManagerApp
{
    // a) Marker interface
    public interface IInventoryItem
    {
        int Id { get; }
        string Name { get; }
        int Quantity { get; set; }
    }

    // b) Product classes
    public class ElectronicItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public string Brand { get; }
        public int WarrantyMonths { get; }

        public ElectronicItem(int id, string name, int quantity, string brand, int warrantyMonths)
        {
            Id = id; Name = name; Quantity = quantity; Brand = brand; WarrantyMonths = warrantyMonths;
        }

        public override string ToString() => $"Electronic(Id={Id}, Name={Name}, Qty={Quantity}, Brand={Brand}, Warranty={WarrantyMonths}m)";
    }

    public class GroceryItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }

        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id; Name = name; Quantity = quantity; ExpiryDate = expiryDate;
        }

        public override string ToString() => $"Grocery(Id={Id}, Name={Name}, Qty={Quantity}, Expiry={ExpiryDate:d})";
    }

    // e) Custom exceptions
    public class DuplicateItemException : Exception { public DuplicateItemException(string msg) : base(msg) { } }
    public class ItemNotFoundException : Exception { public ItemNotFoundException(string msg) : base(msg) { } }
    public class InvalidQuantityException : Exception { public InvalidQuantityException(string msg) : base(msg) { } }

    // d) Generic inventory repository
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private readonly Dictionary<int, T> _items = new();

        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id))
                throw new DuplicateItemException($"Item with ID {item.Id} already exists.");
            _items[item.Id] = item;
        }

        public T GetItemById(int id)
        {
            if (!_items.TryGetValue(id, out var item))
                throw new ItemNotFoundException($"Item with ID {id} not found.");
            return item;
        }

        public void RemoveItem(int id)
        {
            if (!_items.Remove(id))
                throw new ItemNotFoundException($"Item with ID {id} not found.");
        }

        public List<T> GetAllItems() => new(_items.Values);

        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0) throw new InvalidQuantityException("Quantity cannot be negative.");
            var item = GetItemById(id);
            item.Quantity = newQuantity;
        }
    }

    // f) WareHouseManager
    public class Program
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            // Electronics
            _electronics.AddItem(new ElectronicItem(1, "Laptop", 10, "Dell", 24));
            _electronics.AddItem(new ElectronicItem(2, "Smartphone", 20, "Samsung", 12));
            _electronics.AddItem(new ElectronicItem(3, "Headphones", 30, "Sony", 18));

            // Groceries
            _groceries.AddItem(new GroceryItem(101, "Rice (5kg)", 50, DateTime.Today.AddMonths(12)));
            _groceries.AddItem(new GroceryItem(102, "Milk", 100, DateTime.Today.AddDays(14)));
            _groceries.AddItem(new GroceryItem(103, "Eggs (Tray)", 40, DateTime.Today.AddDays(20)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
                Console.WriteLine(item);
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Increased stock for ID {id} by {quantity}. New qty: {item.Quantity}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error: IncreaseStock] {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item with ID {id}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error: RemoveItem] {ex.Message}");
            }
        }

        public static void Main()
        {
            var mgr = new Program();
            try
            {
                mgr.SeedData();

                Console.WriteLine("=== Groceries ===");
                mgr.PrintAllItems(mgr._groceries);

                Console.WriteLine("\n=== Electronics ===");
                mgr.PrintAllItems(mgr._electronics);

                Console.WriteLine("\n=== Exception Scenarios ===");
                // Add duplicate
                try
                {
                    mgr._electronics.AddItem(new ElectronicItem(1, "Tablet", 5, "Apple", 12));
                }
                catch (DuplicateItemException ex) { Console.WriteLine($"[Duplicate] {ex.Message}"); }

                // Remove non-existent
                mgr.RemoveItemById(mgr._groceries, 999);

                // Invalid quantity
                try
                {
                    mgr._groceries.UpdateQuantity(101, -5);
                }
                catch (InvalidQuantityException ex) { Console.WriteLine($"[InvalidQuantity] {ex.Message}"); }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Fatal] {ex.Message}");
            }
        }
    }
}
