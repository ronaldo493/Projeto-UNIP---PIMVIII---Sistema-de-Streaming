using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlayMusicArtista.Utils
{
    public static class JsonHelper
    {
        public static async Task<List<T>> ReadJsonFlexAsync<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                // tenta desserializar como lista
                var lista = JsonSerializer.Deserialize<List<T>>(json, options);
                if (lista != null)
                    return lista;
            }
            catch { }

            try
            {
                // tenta desserializar como objeto único
                var obj = JsonSerializer.Deserialize<T>(json, options);
                if (obj != null)
                    return new List<T> { obj };
            }
            catch { }

            return new List<T>();
        }
    }
}
