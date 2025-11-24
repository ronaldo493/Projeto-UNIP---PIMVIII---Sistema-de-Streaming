using PlayMusicArtista.Models;
using System.Net.Http.Json;
using System.Linq;
using System.Collections.Generic;
using System;

namespace PlayMusicArtista.Playlist
{
    public partial class ComentariosPage : ContentPage
    {
        private readonly int _playlistId;

        public ComentariosPage(int playlistId)
        {
            InitializeComponent();
            _playlistId = playlistId;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                var http = new HttpClient();
                var url = $"http://localhost:5010/playlist/comentario/{_playlistId}";

                var response = await http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Erro", "Falha ao buscar comentários.", "OK");
                    return;
                }

                var lista = await response.Content.ReadFromJsonAsync<List<ComentarioDto>>();
                if (lista == null)
                {
                    await DisplayAlert("Erro", "Resposta inválida da API.", "OK");
                    return;
                }

                // Map para objeto anônimo com campos usados no XAML
                var items = lista.Select(c => new
                {
                    id = c.Id,
                    playlistID = c.PlaylistID,
                    usuarioID = c.UsuarioID,
                    texto = c.Texto,
                    dataCriacao = c.DataCriacao.ToString("g"),
                    nomeUsuario = c.NomeUsuario
                }).ToList();

                ComentariosCollection.ItemsSource = items;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }

        private class ComentarioDto
        {
            public int Id { get; set; }
            public int PlaylistID { get; set; }
            public int UsuarioID { get; set; }
            public string Texto { get; set; } = string.Empty;
            public DateTime DataCriacao { get; set; }
            public string NomeUsuario { get; set; } = string.Empty;
        }
    }
}
