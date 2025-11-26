using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17._4
{
    using System;

    public interface IPlayable
    {
        void Play();
    }

    public class Guitar : IPlayable
    {
        public void Play()
        {
            Console.WriteLine("Брень-брень!");
        }
    }

    public class Piano : IPlayable
    {
        public void Play()
        {
            Console.WriteLine("Тили-ли!");
        }
    }

    class Program
    {
        static void Main()
        {
            IPlayable[] instruments = { new Guitar(), new Piano() };

            foreach (var instrument in instruments)
            {
                instrument.Play();
            }
        }
    }
}
