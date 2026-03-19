using static laba6.Bridge;
using static laba6.Decorator;
using static laba6.Flyweight;
using static laba6.Proxy;

namespace laba6
{
    internal class Program
    {
        static void Main()
        {
            IRenderer renderer = new Renderer2D();

            // Flyweight — повторное использование стиля
            var style = FontStyleFactory.GetStyle("Arial", 12, "Black");

            var circle = new Circle(10, 10, 5, renderer);
            var text = new TextShape(20, 20, "Привет, мир!", style, renderer);

            IImage imageProxy = new ImageProxy("big_picture.png");
            var imageShape = new ImageShape(imageProxy, renderer);

            // Декораторы
            var decoratedCircle = new BorderDecorator(new ShadowDecorator(circle));
            var decoratedText = new TransparencyDecorator(text, 0.5);

            decoratedCircle.Draw();
            Console.WriteLine("---");
            decoratedText.Draw();
            Console.WriteLine("---");
            imageShape.Draw();

            Console.ReadKey();
        }
    }
}
