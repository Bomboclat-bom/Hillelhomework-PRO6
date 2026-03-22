using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_PRO6
{
    public class TypeInspector
    {
        public void Inspect(object obj)
        {
            Type type = obj.GetType();

            Console.WriteLine($" Inspecting: {type.Name} ");


            TransactionInfoAttribute attr = type
                .GetCustomAttribute<TransactionInfoAttribute>();

            if (attr != null)
            {
                Console.WriteLine($"[TransactionInfo] Author: {attr.Author}, Version: {attr.Version}");
            }
            else
            {
                Console.WriteLine("[TransactionInfo] not found.");
            }


            Console.WriteLine("Public properties:");
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo prop in properties)
            {
                object value = prop.GetValue(obj);
                Console.WriteLine($"  {prop.Name} = {value}");
            }


            Console.WriteLine("Changing private field via Reflection...");
            FieldInfo privateField = type.GetField("_hiddenNote",
                BindingFlags.NonPublic | BindingFlags.Instance);

            if (privateField != null)
            {
                privateField.SetValue(obj, "injected by reflection");
                Console.WriteLine($"  _hiddenNote changed to: {privateField.GetValue(obj)}");
            }
            else
            {
                Console.WriteLine("  No private field '_hiddenNote' found.");
            }
        }
    }
}
