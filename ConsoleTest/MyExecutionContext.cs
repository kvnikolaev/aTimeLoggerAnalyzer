using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest
{
    internal static class MyExecutionContext
    {
        private static int _invocationId;
        public static int InvocationId => _invocationId;
        public static string InvocationIdHex => Convert.ToString(_invocationId, 16);

        static MyExecutionContext()
        {
            var rnd = new Random();
            _invocationId = rnd.Next(0, 65535);
        }
    }
}
