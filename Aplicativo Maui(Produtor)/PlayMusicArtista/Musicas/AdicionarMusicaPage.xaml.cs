using PlayMusicArtista.Models;
using PlayMusicArtista.Utils;
using System.Net.Http.Json;

namespace PlayMusicArtista.Musicas
{
    public partial class AdicionarMusicaPage : ContentPage
    {
        private readonly HttpClient _http = new();
        private string _imagemBase64 = "";
        private string _arquivoMusicaBase64 = "";
        private string _nomeArquivoMusica = "";

        public AdicionarMusicaPage(Int32 _idPlaylist)
        {
            InitializeComponent();
        }

        // Selecionar imagem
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

                // Preview
                PreviewImagem.Source = ImageSource.FromStream(() => new MemoryStream(ms.ToArray()));
                PreviewImagem.IsVisible = true;
            }
        }

        // Selecionar arquivo de música
        private async void SelecionarMusica_Clicked(object sender, EventArgs e)
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Selecione o arquivo de música"
            });

            if (result != null)
            {
                _nomeArquivoMusica = result.FileName;

                var stream = await result.OpenReadAsync();
                using MemoryStream ms = new();
                await stream.CopyToAsync(ms);

                _arquivoMusicaBase64 = Convert.ToBase64String(ms.ToArray());

                MusicaSelecionadaLabel.Text = $"Arquivo selecionado: {_nomeArquivoMusica}";
                MusicaSelecionadaLabel.IsVisible = true;
            }
        }

        // Enviar para API
        private async void Salvar_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TituloEntry.Text))
            {
                await DisplayAlert("Erro", "Informe o título.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(_arquivoMusicaBase64))
            {
                await DisplayAlert("Erro", "Selecione um arquivo de música.", "OK");
                return;
            }

            var usuario = Session.UsuarioAtual;

            Conteudo novo = new()
            {
                Titulo = TituloEntry.Text,
                Tipo = TipoEntry.Text ?? "Música",
                CriadorID = usuario.Id,
                NomeCriador = usuario.Nome,
                Arquivo = _arquivoMusicaBase64,
                QtdVisualizacoes = 0,
                Imagem = _imagemBase64
            };

            var response = await _http.PostAsJsonAsync("http://localhost:5010/conteudo/conteudo", novo);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Sucesso", "Música cadastrada!", "OK");
                await Navigation.PopAsync(); // volta para lista
            }
            else
            {
                await DisplayAlert("Erro", "Falha ao salvar música.", "OK");
            }
        }
    }
}
