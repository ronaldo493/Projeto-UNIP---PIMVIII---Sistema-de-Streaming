using PlayMusicArtista.Models;
using System.Net.Http.Json;

namespace PlayMusicArtista.Utils
{
    public static class UsuarioUtils
    {
        private static readonly HttpClient http = new HttpClient();

        public static void PreencheDadosUsuario(int id, string nome, string email, string fotoBase64)
        {
            Session.UsuarioAtual = new Usuario
            {
                Id = id,
                Nome = nome,
                Email = email,
                FotoPerfil = string.IsNullOrWhiteSpace(fotoBase64) ? null : fotoBase64
            };
        }

        /// <summary>
        /// Consulta a API e preenche os dados do usuário.
        /// </summary>
        public static async Task CarregarUsuarioDaApiAsync(int idUsuario)
        {
            try
            {
                if (idUsuario == 1234) //TESTE
                {
                    // Dados mockados para teste local
                    PreencheDadosUsuario
                        (
                            id: 1234,
                            nome: "Usuário de Teste",
                            email: "teste@teste.com.br",
                            fotoBase64: "iVBORw0KGgoAAAANSUhEUgAAAGQAAABkCAYAAABw4pVUAAAAOXRFWHRTb2Z0d2FyZQBNYXRwbG90bGliIHZlcnNpb24zLjguMCwgaHR0cHM6Ly9tYXRwbG90bGliLm9yZy81sbWrAAAACXBIWXMAAAsTAAALEwEAmpwYAAAKTklEQVR4nO2de5BU9f3HP7M7M7szO7szs7szs7sztzO"
                        );
                }


                string url = $"https://apidoronaldo.com/usuarios/{idUsuario}";

                // 🔹 Chamada GET para API
                var result = await http.GetFromJsonAsync<Usuario>(url);

                if (result == null)
                    throw new Exception("A API retornou um objeto vazio.");

                // 🔹 Preenche o model usando a função existente
                PreencheDadosUsuario(
                    id: result.Id,
                    nome: result.Nome,
                    email: result.Email,
                    fotoBase64: result.FotoPerfil
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar dados do usuário: {ex.Message}");
            }
        }
    }
}
