
using EsportsBT;

namespace EsportsForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            AplliBT.Run(
                () => new TournamentForm(),

                () => new Form1(), form => { form.ShowDialog(); },

                () => new TeamsForm(), form => { form.ShowDialog(); },

                form => Application.Run(form)
            );
        }
    }
}
