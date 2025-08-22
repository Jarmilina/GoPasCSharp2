using Lab06_08_ObjectInitializers;

//Employee e = new Employee();


//e.FirstName = "Karel";
//e.LastName = "Novak";

//Employee e = new Employee()
//{
//    FirstName = "Karel",
//    LastName = "Novak"
//};

//Employee e = new Employee(){ FirstName = "Karel", LastName = "Novak" };
////Employee e = new Employee(){ id=1, FirstName = "Karel", LastName = "Novak" };
//Employee e = new Employee(1){ FirstName = "Karel", LastName = "Novak" };
//Employee e = new Employee(1){ FirstName = "Karel", LastName = "Novak", Department = new Department() { Name = "IT" } };

//Console.WriteLine(e.ToString());

//int[] list = new int[4] { 10, 20, 30, 40 };
//int[] list1 = { 10, 20, 30, 40 };
//List<int> list2 = new List<int>() { 10, 20, 30, 40 };


//List<Employee> list3 = new List<Employee> {
//    new Employee(1) { FirstName = "Karel", LastName = "Novak" } };

//Stack<string> stack = new Stack<string>() { "A", "B", "C" };
//Stack<int> stack2 = new Stack<int>() { 1,2,3 };

//string[] letters = new string[] { "A", "B", "C", "D" };
//Console.WriteLine(string.Join(",", letters));

////List<string> list = new List<string>(letters);
//List<string> list = new List<string>(letters)
//{
//    [1] = "b",
//    [3] = "d"
//};

//Console.WriteLine(string.Join(",", list));

//Dictionary<string, string> list5 = new Dictionary<string, string>()
//{
//    ["CZ"] = "Czech republic",
//    ["FR"] = "France"
//};

//Console.WriteLine(string.Join(",", list5));

Developer dev1 = new Developer()
{
    FirstName = "John",
    LastName = "Doe"
};

//dev1.LastName = "Parker";

//page 130