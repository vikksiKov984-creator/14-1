using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Instrument[] band = {
                new Guitar(),
                new Drum()
                , new Instrument() };

          
            foreach (var instrument in band)
            {
                instrument.Play();
            }
        }
    }
}
    