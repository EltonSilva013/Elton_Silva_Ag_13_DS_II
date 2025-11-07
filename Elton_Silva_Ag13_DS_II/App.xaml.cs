using Elton_Silva_Ag13_DS_II.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Elton_Silva_Ag13_DS_II
{
    public partial class App : Application
    {
        public List<Quarto> lista_quartos = new List<Quarto>()
        {
            new Quarto { Descricao = "Quarto Standard", ValorDiariaAdulto = 150.00, ValorDiariaCrianca = 75.00 },
            new Quarto { Descricao = "Quarto Deluxe", ValorDiariaAdulto = 250.00, ValorDiariaCrianca = 125.00 },
            new Quarto { Descricao = "Suíte Executiva", ValorDiariaAdulto = 400.00, ValorDiariaCrianca = 200.00 }
        };
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}