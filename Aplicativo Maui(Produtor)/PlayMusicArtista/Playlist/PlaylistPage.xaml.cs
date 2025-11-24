using PlayMusicArtista.Models;
using PlayMusicArtista.Utils;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace PlayMusicArtista.Playlist
{
    public partial class PlaylistPage : ContentPage
    {
        public ObservableCollection<Models.Playlist> Playlists { get; set; } = new();

        private readonly HttpClient _http = new HttpClient();

        public PlaylistPage()
        {
            InitializeComponent();

            PlaylistsCollection.ItemsSource = Playlists;

            NavigationPage.SetHasBackButton(this, false);
            NavigationPage.SetHasNavigationBar(this, false);

            Menu.MainClicked += Menu_MainClicked;
            Menu.PerfilClicked += Menu_PerfilClicked;
            Menu.SairClicked += Menu_SairClicked;
        }

        private void OnItemPointerEntered(object sender, PointerEventArgs e)
        {
            if (sender is Frame frame)
            {
                frame.BackgroundColor = Color.FromArgb("#2A2A2A"); // mais destacado
                frame.BorderColor = Color.FromArgb("#6C63FF");      // borda brilhante
                frame.Scale = 1.02;                                 // aumenta levemente
            }
        }

        private void OnItemPointerExited(object sender, PointerEventArgs e)
        {
            if (sender is Frame frame)
            {
                frame.BackgroundColor = Color.FromArgb("#1E1E1E");  // volta ao normal
                frame.BorderColor = Color.FromArgb("#444");
                frame.Scale = 1.0;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarAlbunsAsync();
        }

        private async void Menu_MainClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PlayMusicArtista.MainPage());
        }

        private async void Menu_PerfilClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PlayMusicArtista.Perfil.PerfilPage());
        }

        private void Menu_SairClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new NavigationPage(new Login.LoginPage());
        }

        private async void OnPlaylistClicked(object sender, TappedEventArgs e)
        {
            if (e.Parameter is int idPlaylist)
            {

                await Navigation.PushAsync(new PlaylistDetalhesPage(idPlaylist));
            }
        }

        private async Task CarregarAlbunsAsync()
        {
            try
            {
                var idUsuario = Session.UsuarioAtual?.Id ?? 0;

                if (idUsuario == 0)
                {
                    await DisplayAlert("Erro", "Usuário não encontrado na sessão.", "OK");
                    return;
                }

                // Minhas playlists
                Playlists.Clear();
                string urlMinhasPlaylist = $"http://localhost:5010/playlist/criador/{idUsuario}";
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
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private async void AdicionarPlaylistClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdicionarPlaylistPage());
        }
    }
}
