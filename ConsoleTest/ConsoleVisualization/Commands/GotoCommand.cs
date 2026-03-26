using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.ConsoleVisualization.Commands
{
    internal class GotoCommand : ICommand
    {
        public string Name => throw new NotImplementedException();

        public CommandResult Execute(string[] args, IProgress<int> progress)
        {
            throw new NotImplementedException();
        }
    }
}
