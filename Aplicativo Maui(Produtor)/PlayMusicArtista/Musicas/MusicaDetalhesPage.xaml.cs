using System;
using System.IO;
using System.Text.RegularExpressions;
using PlayMusicArtista.Models;
using PlayMusicArtista.Utils;

namespace PlayMusicArtista.Musicas;

public partial class MusicaDetalhesPage : ContentPage
{
    private string _tempAudioPath;
    private Conteudo _musica;
    private readonly HttpClient _http = new HttpClient();
    private readonly int _idMusica;

    public MusicaDetalhesPage(int idMusica)
    {
        InitializeComponent();
        _idMusica = idMusica;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarMusicaAsync();
    }

    private static string CleanBase64(string base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
            return string.Empty;

        // Remove data URI prefix if present (e.g. "data:image/jpeg;base64,....")
        var idx = base64.IndexOf(',');
        if (idx >= 0)
            base64 = base64[(idx + 1)..];

        // Remove whitespace/newlines that can break Convert.FromBase64String
        base64 = Regex.Replace(base64, "\\s+", "");

        return base64.Trim();
    }

    private async Task CarregarMusicaAsync()
    {
        string url = $"http://localhost:5010/conteudo/conteudo/{_idMusica}";

        try
        {
            var response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Erro", "Falha ao buscar música na API.", "OK");
                return;
            }

            // Usa seu helper para tratar objeto OU lista
            var lista = await JsonHelper.ReadJsonFlexAsync<Conteudo>(response);

            if (lista.Count == 0)
            {
                await DisplayAlert("Erro", "Resposta inválida da API.", "OK");
                return;
            }

            _musica = lista[0];

            // Atualiza UI
            lblNomeMusica.Text = _musica.Titulo;

            // Capa
            if (!string.IsNullOrEmpty(_musica.Imagem))
            {
                try
                {
                    var cleaned = CleanBase64(_musica.Imagem);
                    if (!string.IsNullOrEmpty(cleaned))
                    {
                        var bytes = Convert.FromBase64String(cleaned);
                        imgCapa.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
                    }
                }
                catch (FormatException)
                {
                    // Imagem base64 inválida — apenas ignora e não mostra capa
                    imgCapa.Source = null;
                }
            }

            // Áudio
            if (!string.IsNullOrEmpty(_musica.Arquivo))
            {
                CarregarAudioFromBase64(_musica.Arquivo);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }


    private void CarregarAudioFromBase64(string musicaBase64)
    {
        // Limpa arquivo temporário anterior, se houver
        try
        {
            if (!string.IsNullOrEmpty(_tempAudioPath) && File.Exists(_tempAudioPath))
                File.Delete(_tempAudioPath);
        }
        catch { /* ignore */ }

        if (string.IsNullOrWhiteSpace(musicaBase64))
        {
            // não há áudio
            mediaMusica.Source = null;
            return;
        }

        try
        {
            var cleaned = CleanBase64(musicaBase64);
            if (string.IsNullOrEmpty(cleaned))
            {
                mediaMusica.Source = null;
                return;
            }

            byte[] audioBytes = Convert.FromBase64String(cleaned);

            // cria arquivo temporário com extensão .mp3 (ajuste se sua API enviar wav/ogg, etc.)
            string tempFile = Path.Combine(FileSystem.CacheDirectory, $"audio_{Guid.NewGuid():N}.mp3");
            File.WriteAllBytes(tempFile, audioBytes);

            _tempAudioPath = tempFile;

            // Atribui o caminho diretamente — o MediaElement aceita string path
            mediaMusica.Source = _tempAudioPath;

            // play automático
            mediaMusica.Play();
        }
        catch (FormatException)
        {
            // Base64 inválido — trate conforme desejar
            DisplayAlert("Erro", "Arquivo de áudio inválido.", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlert("Erro", $"Falha ao preparar áudio: {ex.Message}", "OK");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        try
        {
            if (!string.IsNullOrEmpty(_tempAudioPath) && File.Exists(_tempAudioPath))
                File.Delete(_tempAudioPath);
        }
        catch { /* ignore */ }
    }
}
