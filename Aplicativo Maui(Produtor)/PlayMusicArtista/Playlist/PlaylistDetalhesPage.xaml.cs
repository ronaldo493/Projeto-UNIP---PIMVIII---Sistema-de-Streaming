using System;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using PlayMusicArtista.Models;
using PlayMusicArtista.Musicas;
using PlayMusicArtista.Utils;

namespace PlayMusicArtista.Playlist;

public partial class PlaylistDetalhesPage : ContentPage
{
    private readonly HttpClient _http = new HttpClient();

    public Models.Playlist PlaylistAtual { get; set; } = new();

    private int _idPlaylist;

    public PlaylistDetalhesPage(int idPlaylist)
    {
        InitializeComponent();

        NavigationPage.SetHasNavigationBar(this, false);

        _idPlaylist = idPlaylist;

        _ = CarregarPlaylistAsync();
    }

    private async Task CarregarPlaylistAsync()
    {
        try
        {
            string url = $"http://localhost:5010/playlist/playlist/{_idPlaylist}";

            var response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Erro", "Não foi possível carregar a playlist.", "OK");
                return;
            }

            // Usa sua função que detecta lista ou objeto
            var listaOuObjeto = await JsonHelper.ReadJsonFlexAsync<Models.Playlist>(response);

            PlaylistAtual = listaOuObjeto.FirstOrDefault();

            if (PlaylistAtual == null)
            {
                await DisplayAlert("Erro", "Playlist não encontrada.", "OK");
                return;
            }

            // Atualiza UI
            lblNomePlaylist.Text = PlaylistAtual.Nome;
            lblQtd.Text = $"{PlaylistAtual.Musicas.Count} músicas";

            listaMusicas.ItemsSource = PlaylistAtual.Musicas;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

    private async void EditarNome_Clicked(object sender, EventArgs e)
    {
        string novoNome = await DisplayPromptAsync("Editar Nome", "Novo nome da playlist:");

        if (string.IsNullOrWhiteSpace(novoNome))
            return;

        PlaylistAtual.Nome = novoNome;
        lblNomePlaylist.Text = novoNome;

        string url = $"http://localhost:5010/playlist/playlist/{_idPlaylist}";

        var response = await _http.PutAsJsonAsync(url, PlaylistAtual);
    }

    private async void Adicionar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdicionarMusicaPage(_idPlaylist));
    }

    private async void AbrirMusica_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is Conteudo musica)
            await Navigation.PushAsync(new MusicaDetalhesPage(musica.Id));
    }

    private async void Comentarios_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ComentariosPage(_idPlaylist));
    }
}
