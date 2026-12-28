using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Actions
{
    internal sealed class ExitAction(string name = "Izlaz") : IMenuAction
    {
        public string Name => name;

        public bool Execute() => true;
    }
}
