namespace EllipseAndCircle
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("****************************************");
                Console.WriteLine("*  KALKULATOR FIGUR GEOMETRYCZNYCH     *");
                Console.WriteLine("****************************************");
                Console.WriteLine("\nWybierz opcję:");
                Console.WriteLine("1. Oblicz pole i obwód elipsy");
                Console.WriteLine("2. Oblicz pole i obwód koła");
                Console.WriteLine("3. Zakończ program");
                Console.Write("\nTwój wybór: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ProcessShape(new Ellipse());
                        break;
                    case "2":
                        ProcessShape(new Circle());
                        break;
                    case "3":
                        running = false;
                        Console.WriteLine("\nDziękuję za skorzystanie z programu!");
                        break;
                    default:
                        Console.WriteLine("\nBłąd: Nieprawidłowa opcja. Wybierz 1, 2 lub 3.");
                        Console.WriteLine("\nNaciśnij dowolny klawisz, aby kontynuować...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ProcessShape(Shape shape)
        {
            Console.WriteLine();
            shape.ReadData();
            shape.ProcessData();
            shape.ShowResults();

            Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
            Console.ReadKey();
        }
    }
}
