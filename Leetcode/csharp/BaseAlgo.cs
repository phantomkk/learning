using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp
{
    public abstract class BaseAlgo
    {
        protected virtual void Print<T>(T[] array)
        {
            array.ToList().ForEach(x => Console.Write($"{x} "));
        }
    }
}
