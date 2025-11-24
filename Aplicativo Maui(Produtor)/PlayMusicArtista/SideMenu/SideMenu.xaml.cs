namespace PlayMusicArtista.SideMenu
{
    public partial class SideMenu : ContentView
    {
        private bool _expanded = false;

        public event EventHandler PerfilClicked;
        public event EventHandler MainClicked;
        public event EventHandler PlaylistClicked;
        public event EventHandler SairClicked;

        public SideMenu()
        {
            InitializeComponent();
        }

        // HOVER
        private void OnHoverEnter(object sender, PointerEventArgs e)
        {
            if (sender is Frame frame)
                frame.BackgroundColor = Color.FromArgb("#333333");
        }

        private void OnHoverExit(object sender, PointerEventArgs e)
        {
            if (sender is Frame frame)
                frame.BackgroundColor = Colors.Transparent;
        }

        // CLIQUES DOS BOTÕES
        private void Perfil_Tapped(object sender, TappedEventArgs e)
            => PerfilClicked?.Invoke(this, EventArgs.Empty);

        private void Main_Tapped(object sender, TappedEventArgs e)
            => MainClicked?.Invoke(this, EventArgs.Empty);

        private void Playlist_Tapped(object sender, TappedEventArgs e)
            => PlaylistClicked?.Invoke(this, EventArgs.Empty);

        private void Sair_Tapped(object sender, TappedEventArgs e)
            => SairClicked?.Invoke(this, EventArgs.Empty);

        // ABRIR E FECHAR MENU
        private void OnMenuTapped(object sender, TappedEventArgs e)
        {
            ToggleMenu();
        }

        private void ToggleMenu()
        {
            var parent = this.Parent;
            while (parent != null && !(parent is Grid))
                parent = (parent as VisualElement)?.Parent;

            if (parent is Grid parentGrid && parentGrid.ColumnDefinitions.Count > 0)
            {
                var menuColumn = parentGrid.ColumnDefinitions[0];

                double from = menuColumn.Width.IsAbsolute ? menuColumn.Width.Value : 60;
                double to = _expanded ? 60 : 200;

                _expanded = !_expanded;

                var animation = new Animation(v =>
                {
                    menuColumn.Width = new GridLength(v);
                }, from, to, Easing.SinInOut);

                animation.Commit(this, "MenuWidthAnimation", length: 200, finished: (v, cancelled) =>
                {
                    LblPerfil.IsVisible = _expanded;
                    LblMain.IsVisible = _expanded;
                    LblPlaylist.IsVisible = _expanded;
                    LblSair.IsVisible = _expanded;
                });
            }

            if (ImgLogo != null && LogoClip != null)
            {
                double clipFrom = _expanded ? 22.5 : 45;
                double clipTo = _expanded ? 45 : 22.5;

                var clipAnim = new Animation(v =>
                {
                    ImgLogo.WidthRequest = v * 2;
                    ImgLogo.HeightRequest = v * 2;

                    LogoClip.Center = new Point(v, v);
                    LogoClip.RadiusX = v;
                    LogoClip.RadiusY = v;

                }, clipFrom, clipTo, Easing.SinInOut);

                clipAnim.Commit(this, "ClipAnimation", length: 200);
            }
        }
    }
}
