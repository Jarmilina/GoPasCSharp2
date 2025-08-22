//using Lab03_03_AdvancedGenereics;
//using InventoryString = Lab03_03_AdvancedGenereics.Inventory<string>;
////using InventoryDict = Lab03_03_AdvancedGenereics.Inventory<string, int>;
//using InventoryDict = Lab03_03_AdvancedGenereics.Inventory<string, long>;


////Inventory<string> simpleInventory = new Inventory<string>();
//InventoryString simpleInventory = new InventoryString();
//simpleInventory.AddItem("Apple", 3);
//simpleInventory.AddItem("Banana");

////Inventory<string, int> keyedInventory = new Inventory<string, int>();
//InventoryDict keyedInventory = new InventoryDict();
//keyedInventory.AddItem(1, "Laptop");
//keyedInventory.AddItem(2, "Monitor");

string[] list = { "Prague", "Brno", "Ostrava", "Pilsen" };

foreach (string item in list)
{
    Console.WriteLine(item);
}

//Array.Sort<string>(list);
Array.Sort(list);

foreach (string item in list)
{
    Console.WriteLine(item);
}

//Console.WriteLine(Array.IndexOf<string>(list, "Prague"));
Console.WriteLine(Array.IndexOf(list, "Prague"));