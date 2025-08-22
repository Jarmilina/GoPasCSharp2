using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11_02_WeakReferenceAndGenerations
{
    class Helper
    {
        StringBuilder sb;
        WeakReference<StringBuilder> wr;

        public void UseObject()
        {
            if (wr == null || !wr.TryGetTarget(out sb))
            {
                sb = new StringBuilder("Hello world");
                wr = new WeakReference<StringBuilder>(sb);
                Console.WriteLine("Created New");
            }
            Console.WriteLine($"Used: {sb.ToString()}");
        }

        public void AllowObjectToBeGarbage()
        {
            sb = null;
            Console.WriteLine("Allowed to be garbaged");
        }

        public bool IsAlive()
        {
            return wr.TryGetTarget(out _);
        }

        public void ShowGenInfo()
        {
            if (IsAlive())
            {
                if (sb != null)
                {
                    Console.WriteLine($"MaxGeneration: {GC.MaxGeneration}," 
                        + $"ObjectGeneration: {GC.GetGeneration(sb)}");
                }
                else
                {
                    Console.WriteLine("Still alive");
                }
            }
            else
            {
                Console.WriteLine("Not alive");
            }
        }
    }
}
