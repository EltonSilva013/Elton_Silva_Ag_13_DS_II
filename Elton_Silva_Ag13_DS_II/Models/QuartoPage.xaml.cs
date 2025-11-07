using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using Elton_Silva_Ag13_DS_II.Models;

namespace Elton_Silva_Ag13_DS_II.Pages
{
    public partial class QuartoPage : ContentPage
    {
        // Lista de tipos de quarto com seus valores (simulando dados)
        private List<Quarto> TiposDeQuarto = new List<Quarto>
        {
            new Quarto { Descricao = "Standard", ValorDiariaAdulto = 100.00, ValorDiariaCrianca = 50.00 },
            new Quarto { Descricao = "Luxo", ValorDiariaAdulto = 150.00, ValorDiariaCrianca = 75.00 },
            new Quarto { Descricao = "Suíte Presidencial", ValorDiariaAdulto = 300.00, ValorDiariaCrianca = 150.00 }
        };

        public QuartoPage()
        {
            InitializeComponent();
            
            // Inicializa o Picker com os tipos de quarto
            QuartoPicker.ItemsSource = TiposDeQuarto;
            QuartoPicker.SelectedIndex = 0; // Seleciona o primeiro por padrão

            // Inicializa as datas
            DataEntradaPicker.Date = DateTime.Today;
            DataSaidaPicker.Date = DateTime.Today.AddDays(1);

            // Calcula o valor inicial
            CalcularDiariaTotal();
        }

        // Método chamado quando o tipo de quarto é alterado
        private void OnQuartoPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularDiariaTotal();
        }

        // Método chamado quando as datas são alteradas
        private void OnDateChanged(object sender, DateChangedEventArgs e)
        {
            // Garante que a data de saída é sempre posterior à de entrada
            if (DataSaidaPicker.Date <= DataEntradaPicker.Date)
            {
                // Se a data de saída for menor ou igual à de entrada,
                // ajusta a data de saída para ser o dia seguinte à entrada.
                if (DataEntradaPicker.Date.HasValue)
                {
                    DataSaidaPicker.Date = DataEntradaPicker.Date.Value.AddDays(1);
                }
            }

            CalcularDiariaTotal();
        }

        // Método chamado quando a quantidade de hóspedes é alterada
        private void OnHospedesChanged(object sender, ValueChangedEventArgs e)
        {
            AdultosLabel.Text = AdultosStepper.Value.ToString();
            CriancasLabel.Text = CriancasStepper.Value.ToString();
            CalcularDiariaTotal();
        }

        // Lógica principal de cálculo
        private void CalcularDiariaTotal()
        {
            // 1. Obter o quarto selecionado
            Quarto quartoSelecionado = QuartoPicker.SelectedItem as Quarto;
            if (quartoSelecionado == null)
            {
                ValorTotalLabel.Text = "R$ 0,00";
                return;
            }

            // 2. Calcular o número de dias
            var duracao = (DataSaidaPicker.Date ?? DateTime.Today) - (DataEntradaPicker.Date ?? DateTime.Today);
            int dias = (int)duracao.TotalDays;
            
            // Atualiza o Label de dias
            DiasLabel.Text = $"Total de Dias: {dias}";

            // Garante que o número de dias é positivo
            if (dias <= 0)
            {
                ValorTotalLabel.Text = "R$ 0,00";
                return;
            }

            // 3. Obter a quantidade de hóspedes
            int adultos = (int)AdultosStepper.Value;
            int criancas = (int)CriancasStepper.Value;

            // 4. Calcular o valor total
            // Cálculo: (dias * adultos * ValorDiariaAdulto) + (dias * criancas * ValorDiariaCrianca)
            double valorAdultos = dias * adultos * quartoSelecionado.ValorDiariaAdulto;
            double valorCriancas = dias * criancas * quartoSelecionado.ValorDiariaCrianca;
            double valorTotal = valorAdultos + valorCriancas;

            // 5. Exibir o valor total
            ValorTotalLabel.Text = valorTotal.ToString("C2"); // "C2" formata como moeda
        }

        // Método para navegar para a página HospedagemContratada
        private async void OnContratarClicked(object sender, EventArgs e)
        {
            // Aqui você pode adicionar a lógica para salvar os dados da hospedagem
            // ...

            // Navega para a página de confirmação
            await Navigation.PushAsync(new HospedagemContratada());
        }
    }
}
