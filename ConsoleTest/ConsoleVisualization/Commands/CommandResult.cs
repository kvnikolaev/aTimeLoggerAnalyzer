using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal class CommandResult
    {
        public ExitCode ExitCode { get; internal set; } 
        public string? VisualMessage { get; internal set; }
        public Exception? Exception { get; internal set; }
        
    }

    internal enum ExitCode
    {
        Fail = -1,
        Done = 0,
        Canceled = 1
    }
}
