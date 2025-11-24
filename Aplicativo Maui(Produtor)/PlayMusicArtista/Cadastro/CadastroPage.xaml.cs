using PlayMusicArtista.Models;
using PlayMusicArtista.Models.Responses;
using System.Net.Http.Json;

namespace PlayMusicArtista.Cadastro
{
    public partial class CadastroPage : ContentPage
    {
        public CadastroPage()
        {
            InitializeComponent();

            NavigationPage.SetHasNavigationBar(this, false);
            NavigationPage.SetHasBackButton(this, false);
        }

        // Hover enter
        private void FrameVoltar_PointerEntered(object sender, PointerEventArgs e)
        {
            if (sender is Frame f)
            {
                f.BackgroundColor = Color.FromArgb("#333333");
                f.BorderColor = Colors.White;
                f.HasShadow = true;
            }
        }

        // Hover exit
        private void FrameVoltar_PointerExited(object sender, PointerEventArgs e)
        {
            if (sender is Frame f)
            {
                f.BackgroundColor = Colors.Transparent;
                f.BorderColor = Colors.Transparent;
                f.HasShadow = false;
            }
        }

        // Clique no frame (voltar)
        private async void FrameVoltar_Tapped(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(NomeEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(SenhaEntry.Text) ||
                string.IsNullOrWhiteSpace(ConfirmarSenhaEntry.Text))
            {
                await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
                return;
            }

            if (SenhaEntry.Text != ConfirmarSenhaEntry.Text)
            {
                await DisplayAlert("Erro", "As senhas não coincidem.", "OK");
                return;
            }

            try
            {
                // Monta o objeto que será enviado para a API
                var cadastro = new Usuario
                {
                    Id = 0,
                    Nome = NomeEntry.Text.Trim(),
                    Email = EmailEntry.Text.Trim(),
                    Senha = SenhaEntry.Text.Trim()
                };

                var http = new HttpClient();

                // URL do endpoint de cadastro
                var url = "http://localhost:5010/usuarios";

                // Envia para API
                var response = await http.PostAsJsonAsync(url, cadastro);

                if (!response.IsSuccessStatusCode)
                {
                    string? error = null;
                    try { error = await response.Content.ReadAsStringAsync(); } catch { }

                    await DisplayAlert("Erro", string.IsNullOrWhiteSpace(error) ? "Falha ao comunicar com o servidor." : error, "OK");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<ResponseCadastroModel>();

                if (result == null || !result.Success)
                {
                    await DisplayAlert("Erro", result?.Mensagem ?? "Cadastro não pôde ser realizado.", "OK");
                    return;
                }

                // Se deu certo, volta para o login:
                await DisplayAlert("Sucesso", result.Mensagem ?? "Cadastro realizado!", "OK");
                await Navigation.PopAsync(); // Volta para login
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Erro inesperado: {ex.Message}", "OK");
            }
        }
    }
}
