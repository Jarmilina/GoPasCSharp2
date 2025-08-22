using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab07_03IEnumerable
{
    class TrainingEnumerator : IEnumerator<Training>
    {
        private int index;
        private List<Training> trainings;
        public TrainingEnumerator(List<Training> trainings)
        {
            this.index = -1;
            this.trainings = trainings;
        }

        public Training Current
        {
            get { return this.trainings[this.index];  }
        }

        object System.Collections.IEnumerator.Current
        {
            get
            {
                return ((IEnumerator <Training>)this).Current;
            }
        }

        //Moves to the next element in the collection
        public bool MoveNext()
        {
            this.index++;
            //Returns false if the end of the collection is reached
            if (this.index >= this.trainings.Count)
            {
                return false;
            }
            return true;
        }

        public void Dispose()
        {
            //No resource cleanup needed for this example
        }

        public void Reset()
        {
            this.index = -1;
        }
    }
}
