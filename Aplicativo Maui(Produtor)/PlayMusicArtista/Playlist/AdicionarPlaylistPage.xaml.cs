using PlayMusicArtista.Models;
using PlayMusicArtista.Utils;
using System.Net.Http.Json;

namespace PlayMusicArtista.Playlist
{
    public partial class AdicionarPlaylistPage : ContentPage
    {
        private readonly HttpClient _http = new();
        private string _imagemBase64 = "";

        public AdicionarPlaylistPage()
        {
            InitializeComponent();
        }

        private async void SelecionarImagem_Clicked(object sender, EventArgs e)
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selecione uma imagem",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                var stream = await result.OpenReadAsync();

                using MemoryStream ms = new();
                await stream.CopyToAsync(ms);

                _imagemBase64 = Convert.ToBase64String(ms.ToArray());

                PreviewImagem.Source = ImageSource.FromStream(() => new MemoryStream(ms.ToArray()));
                PreviewImagem.IsVisible = true;
            }
        }

        private async void Salvar_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomePlaylistEntry.Text))
            {
                await DisplayAlert("Erro", "Informe o nome da playlist.", "OK");
                return;
            }

            var usuario = Session.UsuarioAtual;

            Models.Playlist nova = new()
            {
                Nome = NomePlaylistEntry.Text,
                UsuarioID = usuario.Id,
                FotoPLaylist = _imagemBase64
            };

            var response = await _http.PostAsJsonAsync("http://localhost:5010/playlist/playlist", nova);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Sucesso", "Playlist criada com sucesso!", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Erro", "Falha ao salvar playlist.", "OK");
            }
        }
    }
}
