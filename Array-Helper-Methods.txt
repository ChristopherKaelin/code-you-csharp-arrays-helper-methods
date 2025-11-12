string[] pallets = ["B14", "A11", "B12", "A13"];

Console.WriteLine("");

// SORT THE ARRAY BEFORE PRINTING
// Console.WriteLine("\nSorted...");
// Array.Sort(pallets);

// REVERSE THE ARRAY BEFORE PRINTING
// Console.WriteLine("\nReversed...");
// Array.Reverse(pallets);

// CLEAR FIRST TWO ELEMENTS OF ARRAY BEFORE PRINTING
// Console.WriteLine($"\nClearing 2 ... count: {pallets.Length}");
// Console.WriteLine($"\nBefore: {pallets[0]}");
// Array.Clear(pallets, 0, 2);
// Console.WriteLine($"After: {pallets[0]}");

// CLEAR FIRST TWO ELEMENTS OF ARRAY BEFORE RUNNING ARRAY METHOD
// Console.WriteLine($"Before: {pallets[0].ToLower()}");
// Array.Clear(pallets, 0, 2);
// if (pallets[0] != null)
//   Console.WriteLine($"After: {pallets[0].ToLower()}");
// Console.WriteLine($"Clearing 2 ... count: {pallets.Length}");

// CLEAR FIRST TWO ELEMENTS, PRINT, ADD TWO ELEMENTS, PRINT AGAIN
Array.Clear(pallets, 0, 2);
Console.WriteLine($"Clearing 2 ... count: {pallets.Length}");
foreach (var pallet in pallets)
{
  Console.WriteLine($"-- {pallet}");
}
Console.WriteLine("");
Array.Resize(ref pallets, 6);
Console.WriteLine($"Resizing 6 ... count: {pallets.Length}");
pallets[4] = "C01";
pallets[5] = "C02";
foreach (var pallet in pallets)
{
  Console.WriteLine($"-- {pallet}");
}
// RESIZE THE ARRAY TO SMALLER SIZE
Console.WriteLine("");
Array.Resize(ref pallets, 3);
Console.WriteLine($"Resizing 3 ... count: {pallets.Length}");


// PRINT THE ARRAY
foreach (var pallet in pallets)
{
  Console.WriteLine($"-- {pallet}");
}

Console.WriteLine("");
