using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Hillelhomework_PRO6
{
    public class TransactionStorage
    {
        private JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public string Serialize(List<Transaction> transactions)
        {
            return JsonSerializer.Serialize(transactions, _options);
        }

        public List<Transaction> Deserialize(string json)
        {
            return JsonSerializer.Deserialize<List<Transaction>>(json);
        }

        public void SaveToFile(List<Transaction> transactions, string path)
        {
            string json = Serialize(transactions);
            File.WriteAllText(path, json);
            Console.WriteLine($"Saved to: {path}");
        }

        public List<Transaction> LoadFromFile(string path)
        {
            string json = File.ReadAllText(path);
            return Deserialize(json);
        }
    }
}
