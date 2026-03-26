using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal interface ICommand
    {
        CommandResult Execute(string[] args, IProgress<int>? progress = null);
    }
}
