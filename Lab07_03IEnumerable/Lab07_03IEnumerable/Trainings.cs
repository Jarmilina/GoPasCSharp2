using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab07_03IEnumerable
{
    class Trainings : IEnumerable<Training>
    {
        private List<Training> trainings = new List<Training>
        {
            new Training("Programming C#"),
            new Training("ASP.NET Security"),
            new Training("ASP.NET MVC"),
            new Training("Programming JavaScript")
        };

        //Implements System.Collections.Generic.IEnumerable<>
        public IEnumerator<Training> GetEnumerator()
        {
            return new TrainingEnumerator(this.trainings);
        }

        //Implements System.Collections.Generic.IEnumerable
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }
    }
}
