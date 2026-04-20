using Zoo_Manager;

Console.WriteLine("=== Zoo Manager ===");
Console.WriteLine("Available animals: lion, snake, turtle, wolf, bird, elephant");
Console.WriteLine("Type an animal name to interact with it, or 'quit' to exit.\n");

while (true)
{
    Console.Write("Enter animal type: ");
    string? input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input) || input.ToLower() == "quit")
        break;

    try
    {
        var animal = AnimalFactory.CreateAnimal(input);
        Console.WriteLine($"\n  Feed:     {animal.Feed()}");
        Console.WriteLine($"  Move:     {animal.Move()}");
        Console.WriteLine($"  Vocalize: {animal.Vocalize()}");
        Console.WriteLine();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"  Error: {ex.Message}\n");
    }
}

Console.WriteLine("Goodbye!");
