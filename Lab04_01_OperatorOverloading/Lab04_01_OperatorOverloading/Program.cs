using OO = Lab04_01_OperatorOverloading;

OO.Date d1 = new OO.Date(1, 1, 2014);
Console.WriteLine($"d1: {d1}");

////d1.AddDays(14);
////d1 = d1 + 14;
////Console.WriteLine($"d1: {d1}");

//OO.Date d2= d1 + 14;
//Console.WriteLine($"d2: {d2}");
//Console.WriteLine($"d1: {d1}");

//d1 += 1;
//Console.WriteLine($"d1: {d1}");

////d1++;
//Console.WriteLine((d2++).Day);
//Console.WriteLine((++d2).Day);

//Ex45
OO.Date orderDate = new OO.Date(8, 8, 2025);
OO.Date shippedDate = new OO.Date(8, 8, 2025);
Console.WriteLine(orderDate == shippedDate);

//string s = d1;
//string s = d1.ToString();
//string s = (string)d1;
string s = d1;