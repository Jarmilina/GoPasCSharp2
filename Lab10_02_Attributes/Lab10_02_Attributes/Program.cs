using Lab10_02_Attributes;
using System.Diagnostics;
using System.Reflection;
class Program
{
    static void Main(string[] args)
    {
        Customer customer = new Customer();
        customer.Id = 1;
        //customer.FirstName = "Joe";
        customer.FirstName = "JoeJoeJoeJoeJoeJoe";
        customer.LastName = "Doe";
        //Console.WriteLine(customer.GetName());
        Console.WriteLine(customer.GetFullName());
        AttributeHelper.Validate(customer);

        foreach (string item in AttributeHelper.GetAliases(customer))
        {
            Console.WriteLine(item);
        }
    }
}