using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static laba6.Bridge;

namespace laba6
{
    internal class Decorator
    {
        public abstract class ShapeDecorator : Shape
        {
            protected readonly Shape DecoratedShape;

            protected ShapeDecorator(Shape decoratedShape) : base(decoratedShape.Renderer)
            {
                DecoratedShape = decoratedShape;
            }

            public override void Draw()
            {
                DecoratedShape.Draw();
            }
        }

        public class BorderDecorator : ShapeDecorator
        {
            public BorderDecorator(Shape decoratedShape) : base(decoratedShape) { }

            public override void Draw()
            {
                base.Draw();
                Console.WriteLine("Добавлена рамка");
            }
        }

        public class ShadowDecorator : ShapeDecorator
        {
            public ShadowDecorator(Shape decoratedShape) : base(decoratedShape) { }

            public override void Draw()
            {
                base.Draw();
                Console.WriteLine("Добавлена тень");
            }
        }

        public class TransparencyDecorator : ShapeDecorator
        {
            private readonly double _alpha;

            public TransparencyDecorator(Shape decoratedShape, double alpha) : base(decoratedShape)
            {
                _alpha = alpha;
            }

            public override void Draw()
            {
                base.Draw();
                Console.WriteLine($"Добавлена прозрачность {_alpha}");
            }
        }
    }
}
