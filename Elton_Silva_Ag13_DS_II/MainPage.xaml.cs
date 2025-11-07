using Microsoft.Maui.Controls;
using Elton_Silva_Ag13_DS_II.Pages; // Certifique-se de que este namespace está correto

namespace Elton_Silva_Ag13_DS_II
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Método para atualizar o Label da Idade quando o Stepper for alterado
        private void OnAgeStepperValueChanged(object sender, ValueChangedEventArgs e)
        {
            // O Label está nomeado como AgeLabel no XAML
            AgeLabel.Text = e.NewValue.ToString();
        }

        // NOVO MÉTODO: Salva o perfil e navega para a tela de seleção de quarto
        private async void OnSaveProfileClicked(object sender, EventArgs e)
        {
            // 1. Exibe a mensagem de perfil salvo
            await DisplayAlert("Sucesso", "Perfil salvo com sucesso! Prossiga para a seleção do quarto.", "OK");

            // 2. Navegação para a QuartoPage
            await Navigation.PushAsync(new QuartoPage());
        }
        


        // Método para navegar para a nova tela "Sobre"
        private async void OnAboutClicked(object sender, EventArgs e)
        {
            // Navegação para a AboutPage
            await Navigation.PushAsync(new AboutPage());
        }
    }
}
