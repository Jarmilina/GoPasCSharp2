using Lab05_04_UsingEvents;

static void EventListener(object sender, EventArgs e)
{
    IntListWithChangedEvent list = sender as IntListWithChangedEvent;
    if (list == null) return;

    Console.WriteLine("========================");
    Console.WriteLine("List has been changed. Current items are:");
    foreach (int item in list)
    {
        Console.WriteLine("\t" + item);
    }
    if (list.Count == 0)
    {
        Console.WriteLine("\tNo items");
    }
    Console.WriteLine();
}

static void EventListenerT(object sender, EventArgs e)
{
    ListWithChangedEvent<int> list = sender as ListWithChangedEvent<int>;
    if (list == null) return;

    Console.WriteLine("========================");
    Console.WriteLine("List has been changed. Current items are:");
    foreach (int item in list)
    {
        Console.WriteLine("\t" + item);
    }
    if (list.Count == 0)
    {
        Console.WriteLine("\tNo items");
    }
    Console.WriteLine();
}

IntListWithChangedEvent list = new IntListWithChangedEvent();
//list.Changed = new EventHandler(EventListener);
//list.Changed += new EventHandler(EventListener);
list.Changed += EventListener;
list.Changed += list_Changed;

ListWithChangedEvent<int> listInt = new ListWithChangedEvent<int>();
listInt.Changed += EventListenerT;
listInt.Changed += list_Changed;
listInt.Add(55);

//void list_Changed(object? sender, EventArgs e)
void list_Changed(object? sender, ChangedEventArgs e)
{
    //Console.WriteLine("Changed");
    Console.WriteLine(e.ChangedState);
}

list.Add(1);
list.Add(2);
list.Add(3);

list[0] = 10;

listInt.Add(55);

//foreach (int item in list)
//{
//    Console.WriteLine(item);
//}

list.Clear();