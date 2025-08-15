using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace InventoryApp
{
    // b) Marker interface
    public interface IInventoryEntity 
    { 
        int Id { get; } 
    }

    // a) Immutable record
    public readonly record struct InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

    // c) Generic Inventory Logger
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private readonly List<T> _log = new();
        private readonly string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item) => _log.Add(item);

        public List<T> GetAll() => new(_log);

        public void SaveToFile()
        {
            try
            {
                var json = JsonSerializer.Serialize(_log, new JsonSerializerOptions { WriteIndented = true });
                using var sw = new StreamWriter(_filePath, false);
                sw.Write(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SaveToFile Error] {ex.Message}");
            }
        }

        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    Console.WriteLine("[LoadFromFile] File does not exist. Nothing to load.");
                    return;
                }
                using var sr = new StreamReader(_filePath);
                var json = sr.ReadToEnd();
                var data = JsonSerializer.Deserialize<List<T>>(json);
                _log.Clear();
                if (data != null) _log.AddRange(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LoadFromFile Error] {ex.Message}");
            }
        }
    }

    // f) Integration App
    public class Program
    {
        private InventoryLogger<InventoryItem> _logger;

        public Program(string path)
        {
            _logger = new InventoryLogger<InventoryItem>(path);
        }

        public void SeedSampleData()
        {
            _logger.Add(new InventoryItem(1, "USB-C Cable", 25, DateTime.Today));
            _logger.Add(new InventoryItem(2, "HDMI Adapter", 10, DateTime.Today));
            _logger.Add(new InventoryItem(3, "External HDD 1TB", 5, DateTime.Today));
            _logger.Add(new InventoryItem(4, "SSD 500GB", 8, DateTime.Today));
            _logger.Add(new InventoryItem(5, "Laptop Stand", 12, DateTime.Today));
        }

        public void SaveData() => _logger.SaveToFile();
        public void LoadData() => _logger.LoadFromFile();

        public void PrintAllItems()
        {
            foreach (var item in _logger.GetAll())
            {
                Console.WriteLine($"Id={item.Id}, Name={item.Name}, Qty={item.Quantity}, DateAdded={item.DateAdded:d}");
            }
        }

        public static void Main()
        {
            string filePath = "inventory_data.json";
            var app = new Program(filePath);

            // Seed & Save
            app.SeedSampleData();
            app.SaveData();

            // Simulate new session (clear and reload)
            app = new Program(filePath);
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
