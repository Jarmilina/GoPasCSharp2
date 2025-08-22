// See https://aka.ms/new-console-template for more information
using _02._02_AutomaticProperties;

Console.WriteLine("Hello, World!");


//Person p = new Person();
Employee p = new Employee();
//p.FirstName = "Karel";
p.LastName = "Novak";
//Console.WriteLine("{0} {1}", p.FirstName, p.LastName);
Console.WriteLine("{0}", p.LastName);

//Ex 13
WeekDayNames weekDays = new WeekDayNames();
//weekDays.CurrentWeekDayName = "Sunday";

//weekDays.CurrentWeekDayIndex = 1;
//Console.WriteLine(weekDays.CurrentWeekDayName);
//weekDays.CurrentWeekDayIndex = 2;
//Console.WriteLine(weekDays.CurrentWeekDayName);
//weekDays.CurrentWeekDayIndex = 3;
//Console.WriteLine(weekDays.CurrentWeekDayName);

Console.WriteLine(weekDays[1]);
Console.WriteLine(weekDays[2]);
Console.WriteLine(weekDays[3]);

Console.WriteLine(weekDays["Mo"]);
Console.WriteLine(weekDays["Tu"]);
Console.WriteLine(weekDays["We"]);