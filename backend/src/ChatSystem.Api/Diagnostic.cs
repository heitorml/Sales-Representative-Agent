using System;
using System.Linq;
using OpenAI.Embeddings;

public class Diagnostic
{
    public static void Main()
    {
        var type = typeof(OpenAIEmbedding);
        Console.WriteLine($"Type: {type.FullName}");
        Console.WriteLine("Properties:");
        foreach (var prop in type.GetProperties())
        {
            Console.WriteLine($" - {prop.Name} ({prop.PropertyType.Name})");
        }
        Console.WriteLine("Methods:");
        foreach (var method in type.GetMethods().Where(m => m.IsPublic))
        {
            Console.WriteLine($" - {method.Name}");
        }
    }
}
