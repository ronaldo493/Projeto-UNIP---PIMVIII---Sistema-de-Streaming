using Microsoft.Maui.Controls;
using System;
using System.IO;
using PlayMusicArtista.Utils;

namespace PlayMusicArtista.Perfil
{
    public partial class PerfilPage : ContentPage
    {
        public PerfilPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            NavigationPage.SetHasNavigationBar(this, false);
            NavigationPage.SetHasBackButton(this, false);

            // Inscrever handlers (verifica nulos para evitar exceções em design time)
            if (Menu != null)
            {
                Menu.MainClicked += Menu_MainClicked;
                Menu.PlaylistClicked += Menu_AlbumClicked;
                Menu.SairClicked += Menu_SairClicked;
            }

            CarregarDados();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // remove handlers para evitar multiplas inscricoes
            if (Menu != null)
            {
                Menu.MainClicked -= Menu_MainClicked;
                Menu.PlaylistClicked -= Menu_AlbumClicked;
                Menu.SairClicked -= Menu_SairClicked;
            }
        }

        private async void Menu_MainClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PlayMusicArtista.MainPage());
        }

        private async void Menu_AlbumClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PlayMusicArtista.Playlist.PlaylistPage());
        }

        private void Menu_SairClicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new NavigationPage(new Login.LoginPage());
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
            // Tenta dar Pop na navigation stack; se não houver, substitui root
            if (Navigation?.NavigationStack?.Count > 1)
            {
                await Navigation.PopAsync();
            }
            else
            {
                Application.Current.MainPage = new NavigationPage(new MainPage());
            }
        }

        private void CarregarDados()
        {
            var user = Session.UsuarioAtual;

            if (user == null)
            {
                LblNome.Text = "Usuário não carregado";
                LblEmail.Text = "";
                return;
            }

            LblNome.Text = user.Nome;
            LblEmail.Text = user.Email;

            if (!string.IsNullOrEmpty(user.FotoPerfil))
            {
                try
                {
                    byte[] bytes = Convert.FromBase64String(user.FotoPerfil);
                    ImagemPerfil.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                }
                catch
                {
                    // se a imagem for inválida, usa imagem padrão
                    ImagemPerfil.Source = "profile_placeholder.png";
                }
            }
            else
            {
                ImagemPerfil.Source = "profile_placeholder.png";
            }
        }

        private async void Foto_Tapped(object sender, TappedEventArgs e)
        {
            await FotoFrame.ScaleTo(1.15, 150);
            await FotoFrame.ScaleTo(1.00, 150);
        }

        private async void BtnEditar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EditProfilePage());
        }
    }
}
