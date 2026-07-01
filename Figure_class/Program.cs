namespace Figure_class
{

    //Створить абстрактний базовий клас «Фігура» з абстрактними методами для підрахунку площі.
    //Створить похідні класи: прямокутник, коло, прямокутний трикутник, 
    //трапеція зі своїми реалізаціями методу для підрахунку площі. 
    //Для перевірки визначте масив посилань References на абстрактний 
    //клас яким присвоюються адреси різних об’єктів класів-нащадків
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Figure Square!");

            Figure[] figures =
        {
            new Rectangle(5.0, 4.0),
            new Circle(3.0),
            new RightTriangle(3.0, 4.0),
            new Trapezoid(4.0, 6.0, 5.0),
            new Trapezoid(6, 10, 5)
        };

            Console.WriteLine("=== Information about Figures ===\n");

            foreach (Figure figure in figures)
            {
                figure.ShowInfo();
            }


        }
    }

    public abstract class Figure
    {
        public abstract double GetArea();

        public virtual void ShowInfo()
        {
            Console.WriteLine("Geometric Figure");
        }
    }

    public class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Figure: Rectangle | Side А: {Width}, Side B: {Height} | Area: {GetArea():F2}");
        }
    }

    public class Circle : Figure
    {
        public double Radius { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Figure: Circle | Radius: {Radius} | Area: {GetArea():F2}");
        }
    }

    public class RightTriangle : Figure
    {
        public double Base { get; set; }
        public double Height { get; set; }
        public RightTriangle(double @base, double height)
        {
            Base = @base;
            Height = height;
        }

        public override double GetArea()
        {
            return 0.5 * Base * Height;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Figure: Right Triangle | Base: {Base}, Height: {Height} | Area: {GetArea():F2}");
        }
    }

    public class Trapezoid : Figure
    {
        public double BaseA { get; set; }
        public double BaseB { get; set; }
        public double Height { get; set; }

        public Trapezoid(double baseA, double baseB, double height)
        {
            BaseA = baseA;
            BaseB = baseB;
            Height = height;
        }

        public override double GetArea()
        {
            return 0.5 * (BaseA + BaseB) * Height;
        }
        public override void ShowInfo()
        {
            Console.WriteLine($"Figure: Trapezoid | Base А: {BaseA}, Base B: {BaseB}, Heighrt: {Height} | Area: {GetArea():F2}");
        }
    }



}
