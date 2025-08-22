//int number = 10;
//var number = 10;
//var number = "ABC";

//var number;
//number = 1;

//number = "ABC";

//System.Text.StringBuilder sb = new System.Text.StringBuilder();
var sb = new System.Text.StringBuilder();
//System.Text.StringBuilder sb2 = new();
System.Text.StringBuilder sb2 = new(1000);

//int[] list = { 1, 2, 3, 4 };
//var list = { 1, 2, 3, 4 };
var list = new int[4] { 1, 2, 3, 4 };

foreach (int item in list)
{
    Console.WriteLine(item);
}