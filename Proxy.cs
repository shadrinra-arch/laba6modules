using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace laba6
{
    internal class Proxy
    {
        public interface IImage
        {
            void Draw(Bridge.IRenderer renderer);
        }

        public class RealImage : IImage
        {
            private readonly string _filename;

            public RealImage(string filename)
            {
                _filename = filename;
                Load();
            }

            private void Load()
            {
                Console.WriteLine($"Загрузка изображения {_filename} (ресурсоёмко)...");
                // Реальная загрузка
            }

            public void Draw(Bridge.IRenderer renderer)
            {
                Console.WriteLine($"Отрисовка изображения {_filename} через {renderer.GetType().Name}");
            }
        }

        public class ImageProxy : IImage
        {
            private readonly string _filename;
            private RealImage _realImage;

            public ImageProxy(string filename)
            {
                _filename = filename;
            }

            public void Draw(Bridge.IRenderer renderer)
            {
                if (_realImage == null)
                {
                    _realImage = new RealImage(_filename);
                }
                _realImage.Draw(renderer);
            }
        }
    }
}
