using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.DataModel
{
    [AttributeUsage(AttributeTargets.Property)]
    internal class DataFieldAttribute : Attribute
    {
        public int Index { get; }

        public DataFieldAttribute()
        {

        }

        public DataFieldAttribute(int index)
        {
            this.Index = index;
        }
    }
}
