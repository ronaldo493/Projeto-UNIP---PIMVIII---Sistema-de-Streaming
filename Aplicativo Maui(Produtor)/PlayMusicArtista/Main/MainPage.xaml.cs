using Microsoft.Maui.Controls;
using PlayMusicArtista.Models;
using PlayMusicArtista.Musicas;
using PlayMusicArtista.Playlist;
using PlayMusicArtista.Utils;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace PlayMusicArtista
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Models.Playlist> Playlists { get; set; } = new();
        public ObservableCollection<ItemPlaylist> ItemPlaylists { get; set; } = new();
        public ObservableCollection<Conteudo> Top10 { get; set; } = new();

        private readonly HttpClient _http = new HttpClient();

        public MainPage()
        {
            InitializeComponent();

            NavigationPage.SetHasBackButton(this, false);
            NavigationPage.SetHasNavigationBar(this, false);

            Menu.PlaylistClicked += Menu_PlaylistClicked;
            Menu.PerfilClicked += Menu_PerfilClicked;
            Menu.SairClicked += Menu_SairClicked;

            PlaylistsCollection.ItemsSource = Playlists;
            Top10Collection.ItemsSource = Top10;
            
            CarregarDadosAsync();
        }

        private async void Menu_PlaylistClicked(object sender, EventArgs e) =>
            await Navigation.PushAsync(new Playlist.PlaylistPage());

        private async void Menu_PerfilClicked(object sender, EventArgs e) =>
            await Navigation.PushAsync(new Perfil.PerfilPage());

        private void Menu_SairClicked(object sender, EventArgs e) =>
            Application.Current.MainPage = new NavigationPage(new Login.LoginPage());

        private async void OnMusicaClicked(object sender, EventArgs e)
        {
            if (sender is Frame frame && frame.BindingContext is Conteudo musica)
            {
                await Navigation.PushAsync(new MusicaDetalhesPage(musica.Id));
            }
        }

        private void OnItemPointerEntered(object sender, PointerEventArgs e)
        {
            if (sender is Frame f)
            {
                f.BackgroundColor = Color.FromArgb("#333333");
                f.BorderColor = Color.FromArgb("#777777");
            }
        }

        private void OnItemPointerExited(object sender, PointerEventArgs e)
        {
            if (sender is Frame f)
            {
                f.BackgroundColor = Color.FromArgb("#1F1F1F");
                f.BorderColor = Color.FromArgb("#555555");
            }
        }

        private async void OnPlaylistClicked(object sender, TappedEventArgs e)
        {
            if (e.Parameter is int idPlaylist)
            {

                await Navigation.PushAsync(new PlaylistDetalhesPage(idPlaylist));
            }
        }

        private async void CarregarDadosAsync()
        {
            try
            {
                int idCriador = Session.UsuarioAtual?.Id ?? 0;

                if (idCriador == 0)
                    Application.Current.MainPage = new NavigationPage(new Login.LoginPage());

                // Minhas playlists
                Playlists.Clear();
                string urlMinhasPlaylist = $"http://localhost:5010/playlist/criador/{idCriador}";
                var responsePlaylist = await _http.GetAsync(urlMinhasPlaylist);
                if (responsePlaylist.IsSuccessStatusCode)
                {
                    var lista = await responsePlaylist.Content.ReadFromJsonAsync<List<Models.Playlist>>();

                    if (lista != null)
                    {
                        foreach (var p in lista)
                            Playlists.Add(p);
                    }
                }
                else
                {
                    // Se falhar na chamada, mostra alerta e continua com lista vazia
                    await DisplayAlert("Erro", "Falha ao carregar playlists da API.", "OK");
                }

                // Top 10
                string urlTop10 = $"http://localhost:5010/conteudo/top10/{idCriador}";
                var responseTop10 = await _http.GetAsync(urlTop10);
                if (responseTop10.IsSuccessStatusCode)
                {
                    var listaTop10 = await JsonHelper.ReadJsonFlexAsync<Models.Conteudo>(responseTop10);
                    Top10.Clear();
                    foreach (var p in listaTop10)
                        Top10.Add(p);
                }
                else
                {
                    // Se falhar na chamada, mostra alerta e continua com lista vazia
                    await DisplayAlert("Erro", "Falha ao carregar Top 10 da API.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}
