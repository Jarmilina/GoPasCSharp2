using Lab07_03IEnumerable;
using MyLinq;

static void Main(string[] args)
{
    //   Trainings trainings = new Trainings();
    //foreach (Training training in trainings)
    //{
    //       Console.WriteLine(training.Name);
    //}

    //Trainings trainings = new Trainings();
    //foreach (Training training in trainings
    //    .MyFindAll(a => a.Name.Contains("ASP")));

  //  Trainings trainings = new Trainings();
  //  foreach (Training training in trainings
  //      .MyFindAll(a => a.Name.Contains("ASP"))
		//.MyFindAll(t => t.Name.Contains("MVC"))) ;

    List<Training> trainings = new List<Training>()
	{
	new Training("Programming C#"),
	new Training("ASP.NET Security"),
	new Training("ASP.NET MVC"),
	new Training("Programming JavaScript")
	};
}

namespace MyLinq
{
	static class IEnumerableExtender
	{
		public static IEnumerable<T> MyFindAll<T>(this IEnumerable<T> list, Predicate<T> fn)
		{
			List<T> result = new List<T>();
			foreach (var item in list)
			{
				if (fn(item))
				{
					result.Add(item);
				}
			}
			return result;
		}
	}
}