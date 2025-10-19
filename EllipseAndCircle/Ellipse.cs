namespace EllipseAndCircle
{
     public class Ellipse : Shape
    {
        protected double a; // Pierwsza półoś
        protected double b; // Druga półoś
        protected double area; // Pole
        protected double perimeter; // Obwód

        public override void ReadData() // Wczytuje póosie a i b z klawiatury
        {
            a = ReadPositiveValue("Podaj długość pierwszej półosi (a): ");
            b = ReadPositiveValue("Podaj długość drugiej półosi (b): ");
        }

        public override void ProcessData() // Oblicza pole i obwód elipsy
        {
            area = Math.PI * a * b;
            perimeter = Math.PI * (1.5 * (a + b) - Math.Sqrt(a * b));
        }

        public override void ShowResults() // Wyświetla póosie oraz wyniki z dokladością do dwóch miejsc po przecinku
        {
            Console.WriteLine("\n=== Wyniki dla elipsy ===");
            Console.WriteLine($"Pierwsza półoś (a): {a:F2}");
            Console.WriteLine($"Druga półoś (b): {b:F2}");
            Console.WriteLine($"Pole powierzchni: {area:F2}");
            Console.WriteLine($"Obwód (przybliżony): {perimeter:F2}");
        }

        protected double ReadPositiveValue(string prompt)
        {
            double value;
            bool isValid;

            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                isValid = double.TryParse(input, out value) && value > 0;

                if (!isValid)
                {
                    Console.WriteLine("Błąd: Wartość musi być liczbą dodatnią (> 0). Spróbuj ponownie.");
                }
            } while (!isValid);

            return value;
        }
    }
}
