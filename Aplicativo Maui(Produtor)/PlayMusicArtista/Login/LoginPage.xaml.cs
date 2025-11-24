using PlayMusicArtista.Cadastro;
using PlayMusicArtista.Models;
using PlayMusicArtista.Models.Responses;
using PlayMusicArtista.Utils;
using System.Net.Http.Json;

namespace PlayMusicArtista.Login
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();

            NavigationPage.SetHasNavigationBar(this, false); // Oculta a barra de navegação
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string? email = EmailEntry.Text?.Trim();
            string? password = PasswordEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
                return;
            }

            try
            {
                var http = new HttpClient();

                // Corpo enviado para API (propriedades com os nomes esperados: email e senha)
                var payload = new
                {
                    email = email,
                    senha = password
                };

                // URL do endpoint de login
                var url = "http://localhost:5010/auth/login";

                var response = await http.PostAsJsonAsync(url, payload);

                if (!response.IsSuccessStatusCode)
                {
                    // Tenta obter mensagem de erro no corpo, se existir
                    string? error = null;
                    try
                    {
                        error = await response.Content.ReadAsStringAsync();
                    }
                    catch { }

                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        await DisplayAlert("Falha", "Usuário ou senha incorretos.", "OK");
                        return;
                    }

                    await DisplayAlert("Erro", string.IsNullOrWhiteSpace(error) ? "Falha ao comunicar com o servidor." : error, "OK");
                    return;
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponseModel>();

                if (result == null || result.Usuario == null)
                {
                    await DisplayAlert("Erro", "Resposta inválida do servidor.", "OK");
                    return;
                }

                // Armazena token na sessão para uso futuro
                Session.Token = result.Token;

                // Preenche dados do usuário na sessão
                UsuarioUtils.PreencheDadosUsuario(
                    id: result.Usuario.Id,
                    nome: result.Usuario.Nome,
                    email: result.Usuario.Email,
                    fotoBase64: result.Usuario.FotoPerfil
                );

                // Navega para tela principal
                await Navigation.PushAsync(new MainPage());
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Erro inesperado: {ex.Message}", "OK");
            }
        }

        private async void OnRegisterTapped(object sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new CadastroPage());
        }

        private void OnTogglePasswordVisibility(object sender, EventArgs e)
        {
            // Alternar a visibilidade da senha
            PasswordEntry.IsPassword = !PasswordEntry.IsPassword;

            // Trocar o ícone conforme o estado
            var imageButton = sender as ImageButton;
            if (imageButton != null)
            {
                imageButton.Source = PasswordEntry.IsPassword ? "eye_closed.png" : "eye_open.png";
            }
        }
    }
}
