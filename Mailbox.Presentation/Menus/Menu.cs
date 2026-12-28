using Mailbox.Presentation.Helpers;
using Mailbox.Presentation.Interfaces;

namespace Mailbox.Presentation.Menus
{
    internal abstract class Menu
    {
        protected abstract string? Title { get; }
        protected abstract Dictionary<string, IMenuAction> BuildOptions();

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"====== {Title} ======\n");
                var options = BuildOptions();

                foreach (var (key, option) in options)
                    Console.WriteLine($"{key} - {option.Name}");

                Console.WriteLine();

                IMenuAction? selected;
                while (true)
                {
                    var choice = Reader.ReadString("Unesite izbor");

                    if (!options.TryGetValue(choice, out selected))
                    {
                        Writer.Error("Nevaljan izbor, pokušajte ponovno.");
                        continue;
                    }
                    else
                        break;
                }

                if (selected!.Execute())
                    return;
            }
        }
    }
}
