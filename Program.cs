using System;
using System.Text;
using task_6.Bridge;
using task_6.Decorator;
using task_6.Flyweight;
using task_6.Proxy;

class Program
{
    static void Main()
    {

        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("\n[Лаб 6]");
        var circle = new Circle(new VectorRenderer());
        var decorated = new ShadowDecorator(new BorderDecorator(circle));

        decorated.Draw();

        Console.WriteLine("\n[Flyweight]");

        var text = new TextRenderer();
        text.Render("HELLO");

        Console.WriteLine("\n[Proxy]");

        IImage image = new ImageProxy("photo.png");

        Console.WriteLine("[Изображение создано]");
        image.Display();
        image.Display();
    }
}