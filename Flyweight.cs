using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6
{
    internal class Flyweight
    {
        public class FontStyle
        {
            public string FontName { get; }
            public int Size { get; }
            public string Color { get; }

            public FontStyle(string fontName, int size, string color)
            {
                FontName = fontName;
                Size = size;
                Color = color;
            }

            public override string ToString() => $"{FontName}, {Size}pt, {Color}";
        }

        public class FontStyleFactory
        {
            private static readonly Dictionary<string, FontStyle> _styles = new();

            public static FontStyle GetStyle(string fontName, int size, string color)
            {
                string key = $"{fontName}_{size}_{color}";
                if (!_styles.ContainsKey(key))
                {
                    _styles[key] = new FontStyle(fontName, size, color);
                }
                return _styles[key];
            }
        }
    }
}
