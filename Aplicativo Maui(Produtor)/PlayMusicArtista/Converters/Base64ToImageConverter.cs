using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Maui.Controls;

namespace PlayMusicArtista.Converters
{
    public class Base64ToImageConverter : IValueConverter
    {
        // Regex para detectar "data:image/...;base64,"
        private static readonly Regex DataUrlRegex = new Regex(@"^data:image\/[a-zA-Z]+;base64,",
                                                               RegexOptions.Compiled);

        // Construtor público padrão (implícito, mas importante ser público)
        public Base64ToImageConverter() { }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value == null) return null;

                var str = value as string;
                if (string.IsNullOrWhiteSpace(str)) return null;

                if (DataUrlRegex.IsMatch(str))
                    str = DataUrlRegex.Replace(str, "");

                str = str.Trim();

                if (str.Length < 10) return null;

                byte[] imageBytes = System.Convert.FromBase64String(str);

                // Retorna um ImageSource criado a partir do stream
                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
