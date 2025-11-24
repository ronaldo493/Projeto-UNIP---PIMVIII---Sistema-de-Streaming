using System;
using System.Collections.Generic;
using System.Text;

namespace PlayMusicArtista.Utils
{
    public static class ViewExtensions
    {
        public static Task ResizeTo(this VisualElement view, Size size, uint length)
        {
            return view.LayoutTo(new Rect(view.X, view.Y, size.Width, size.Height), length);
        }
    }
}
