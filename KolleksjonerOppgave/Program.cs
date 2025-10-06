using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string minStreng = "Hei verden";
        int mittTall = 42;
        double minDesimal = 3.14159;

        object[] mixedArray = { minStreng, mittTall, minDesimal };
        Console.WriteLine("Array opprettet med: " + string.Join(", ", mixedArray));

        List<object> mixedList = new List<object> { minStreng, mittTall, minDesimal };
        Console.WriteLine("List opprettet med: " + string.Join(", ", mixedList));

        Dictionary<string, object> mixedDict = new Dictionary<string, object>
        {
            { "strengVerdi", minStreng },
            { "intVerdi", mittTall },
            { "doubleVerdi", minDesimal }
        };
        Console.WriteLine("Dictionary opprettet med: " + string.Join(", ", mixedDict.Keys));

        Console.WriteLine("\n=== Utskrift med loops ===");

        Console.WriteLine("\n--- Array (foreach) ---");
        foreach (var item in mixedArray)
        {
            Console.WriteLine($"Element: {item} (type: {item.GetType().Name})");
        }

        Console.WriteLine("\n--- List (for-loop) ---");
        for (int i = 0; i < mixedList.Count; i++)
        {
            Console.WriteLine($"Indeks {i}: {mixedList[i]} (type: {mixedList[i].GetType().Name})");
        }

        Console.WriteLine("\n--- Dictionary (foreach) ---");
        foreach (var kvp in mixedDict)
        {
            Console.WriteLine($"Nøkkel '{kvp.Key}': Verdi = {kvp.Value} (type: {kvp.Value.GetType().Name})");
        }

        Console.WriteLine("\nFerdig! Trykk en tast for å avslutte.");
        Console.ReadKey();
    }
}