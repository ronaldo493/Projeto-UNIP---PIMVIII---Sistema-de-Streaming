using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
using PlayMusicArtista.Models;
using PlayMusicArtista.Utils;
using PlayMusicArtista.Models.Responses;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System;
using System.IO;

namespace PlayMusicArtista.Perfil
{
    public partial class EditProfilePage : ContentPage
    {
        private string? imagemBase64;

        public EditProfilePage()
        {
            InitializeComponent();

            NavigationPage.SetHasNavigationBar(this, false);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            var user = Session.UsuarioAtual;

            // Preenche campos
            if (NomeEntry != null) NomeEntry.Text = user.Nome;
            if (EmailEntry != null) EmailEntry.Text = user.Email;
            if (SenhaEntry != null) SenhaEntry.Text = string.Empty;

            // Carrega imagem se existir
            if (!string.IsNullOrEmpty(user.FotoPerfil))
            {
                try
                {
                    byte[] bytes = Convert.FromBase64String(user.FotoPerfil);
                    if (PreviewImagem != null)
                        PreviewImagem.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                    imagemBase64 = user.FotoPerfil;
                }
                catch
                {
                    if (PreviewImagem != null)
                        PreviewImagem.Source = "profile_placeholder.png";
                }
            }
            else
            {
                if (PreviewImagem != null)
                    PreviewImagem.Source = "profile_placeholder.png";
            }
        }

        private async void BtnSalvar_Clicked(object sender, EventArgs e)
        {
            // Validações básicas
            if (this.NomeEntry == null || this.EmailEntry == null)
            {
                await DisplayAlert("Erro", "Erro interno: campos não carregados.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(NomeEntry.Text) || string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                await DisplayAlert("Erro", "Nome e email são obrigatórios.", "OK");
                return;
            }

            try
            {
                var user = Session.UsuarioAtual;

                var updated = new Usuario
                {
                    Id = user.Id,
                    Nome = NomeEntry.Text.Trim(),
                    Email = EmailEntry.Text.Trim(),
                    Senha = string.IsNullOrWhiteSpace(SenhaEntry?.Text) ? user.Senha : SenhaEntry.Text.Trim(),
                    FotoPerfil = imagemBase64 ?? user.FotoPerfil
                };

                var http = new HttpClient();

                // Se temos token, adiciona header
                if (!string.IsNullOrWhiteSpace(Session.Token))
                {
                    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Session.Token);
                }

                var url = $"http://localhost:5010/usuarios/{user.Id}";
                var response = await http.PutAsJsonAsync(url, updated);

                if (!response.IsSuccessStatusCode)
                {
                    // tenta extrair mensagem do corpo
                    string? error = null;
                    try { error = await response.Content.ReadAsStringAsync(); } catch { }

                    await DisplayAlert("Erro", string.IsNullOrWhiteSpace(error) ? "Falha ao salvar usuário." : error, "OK");
                    return;
                }

                // Lê o corpo e valida propriedade success
                var result = await response.Content.ReadFromJsonAsync<ResponseCadastroModel>();
                if (result == null || !result.Success)
                {
                    await DisplayAlert("Erro", result?.Mensagem ?? "Falha ao atualizar perfil.", "OK");
                    return;
                }

                // Atualiza sessão local somente se API confirmou sucesso
                Session.UsuarioAtual = updated;

                await DisplayAlert("Sucesso", result.Mensagem ?? "Perfil atualizado com sucesso.", "OK");

                // Volta para PerfilPage
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Erro ao salvar: {ex.Message}", "OK");
            }
        }

        private async void BtnCancelar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
