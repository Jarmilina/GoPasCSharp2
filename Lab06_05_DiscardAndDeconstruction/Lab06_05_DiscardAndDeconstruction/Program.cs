using System.Formats.Asn1;
using System.Reflection.Metadata;
using DD = Lab06_05_DiscardAndDeconstruction;


//DD.Rectangle rectangle = new DD.Rectangle(10, 20);
//double width;
//double height;
//double perimeter;
//double area;
////rectangle.Stats(out width, out height, out perimeter, out area);
////rectangle.Stats(out double width, out double height, out double perimeter, out double area);
////rectangle.Stats(out _, out _, out _, out double area);
//rectangle.Stats(out _, out _, out _, out var area);
//Console.WriteLine("Area of rectangle is " + area);

DD.Rectangle rectangle = new DD.Rectangle(10, 20);
//var stats = rectangle.GetStats();
//(double width, double height, double perimeter, double area) stats = rectangle.GetStats();
//(width, height, perimeter, area) = rectangle.GetStats();
//Console.WriteLine("Are of rectangle is " + stats.area);
//(double width, double height, double perimeter, double area) = rectangle.GetStats();
//(_, _, _ , double area) = rectangle.GetStats();
//(_, _, _ , var area) = rectangle.GetStats();

//var (width, height) = rectangle;
//var (width, height, perimeter, area) = rectangle;
var (_, _, _, area) = rectangle;
Console.WriteLine();

Console.WriteLine(("Are of rectangle is " + area));