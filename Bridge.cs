using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static laba6.Flyweight;
using static laba6.Proxy;

namespace laba6
{

    internal class Bridge
    {
        public interface IRenderer
        {
            void DrawCircle(int x, int y, int radius);
            void DrawText(int x, int y, string text, FontStyle style);
            void DrawImage(IImage image);
        }

        public class Renderer2D : IRenderer
        {
            public void DrawCircle(int x, int y, int radius)
            {
                Console.WriteLine($"2D: Круг в ({x},{y}) радиус {radius}");
            }

            public void DrawText(int x, int y, string text, FontStyle style)
            {
                Console.WriteLine($"2D: Текст '{text}' в ({x},{y}) стилем {style}");
            }

            public void DrawImage(IImage image)
            {
                Console.WriteLine("2D: Отрисовка изображения.");
                image.Draw(this);
            }
        }

        public class Renderer3D : IRenderer
        {
            public void DrawCircle(int x, int y, int radius)
            {
                Console.WriteLine($"3D: Круг в 3D ({x},{y},0) радиус {radius}");
            }

            public void DrawText(int x, int y, string text, FontStyle style)
            {
                Console.WriteLine($"3D: Текст '{text}' в 3D ({x},{y},0) стилем {style}");
            }

            public void DrawImage(IImage image)
            {
                Console.WriteLine("3D: Отрисовка изображения в 3D.");
                image.Draw(this);
            }
        }

        public abstract class Shape
        {
            public readonly IRenderer Renderer;

            public Shape(IRenderer renderer)
            {
                Renderer = renderer;
            }

            public abstract void Draw();
        }

        public class Circle : Shape
        {
            private readonly int _x, _y, _radius;

            public Circle(int x, int y, int radius, IRenderer renderer) : base(renderer)
            {
                _x = x;
                _y = y;
                _radius = radius;
            }

            public override void Draw()
            {
                Renderer.DrawCircle(_x, _y, _radius);
            }
        }

        public class TextShape : Shape
        {
            private readonly int _x, _y;
            private readonly string _text;
            private readonly FontStyle _style;

            public TextShape(int x, int y, string text, FontStyle style, IRenderer renderer) : base(renderer)
            {
                _x = x;
                _y = y;
                _text = text;
                _style = style;
            }

            public override void Draw()
            {
                Renderer.DrawText(_x, _y, _text, _style);
            }
        }

        public class ImageShape : Shape
        {
            private readonly IImage _image;

            public ImageShape(IImage image, IRenderer renderer) : base(renderer)
            {
                _image = image;
            }

            public override void Draw()
            {
                Renderer.DrawImage(_image);
            }
        }

    }
}
