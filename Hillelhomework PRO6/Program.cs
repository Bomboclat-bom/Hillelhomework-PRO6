using Hillelhomework_PRO6;



List<Transaction> transactions = new List<Transaction>
{
    new Transaction
    {
        Id = 1,
        Amount = 1500.00m,
        Currency = "USD",
        SenderName = "Alice Johnson",
        SecretAuthCode = "TOP_SECRET_123"
    },
    new Transaction
    {
        Id = 2,
        Amount = 750.50m,
        Currency = "EUR",
        SenderName = "Bob Smith",
        SecretAuthCode = "HIDDEN_CODE_456"
    }
};

Console.WriteLine(" TYPE INSPECTOR ");
TypeInspector inspector = new TypeInspector();
inspector.Inspect(transactions[0]);

Console.WriteLine(" SERIALIZATION ");
TransactionStorage storage = new TransactionStorage();

string json = storage.Serialize(transactions);
Console.WriteLine("JSON output:");
Console.WriteLine(json);

storage.SaveToFile(transactions, "transactions.json");
Console.WriteLine(" DESERIALIZATION ");
List<Transaction> loaded = storage.LoadFromFile("transactions.json");

foreach (Transaction t in loaded)
{
    Console.WriteLine($"Id: {t.Id}");
    Console.WriteLine($"Amount: {t.Amount} {t.Currency}");
    Console.WriteLine($"Sender: {t.SenderName}");
    Console.WriteLine($"SecretAuthCode: {t.SecretAuthCode ?? "null (hidden — correct!)"}");
    Console.WriteLine();
}