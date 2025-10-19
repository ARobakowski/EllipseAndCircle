namespace EllipseAndCircle
{
    public class Circle : Ellipse
    {
        private double radius;

        public override void ReadData() // Wczytuje promień koła z klawiatury
        {
            radius = ReadPositiveValue("Podaj promień koła (r): ");
            a = radius;
            b = radius;
        }

        public override void ProcessData() // Korzysta z implementacji klasy Eclipse do obliczenia pola i obwodu
        {
            base.ProcessData();
        }

        public override void ShowResults() // Wyświetla wyniki
        {
            Console.WriteLine("\n=== Wyniki dla koła ===");
            Console.WriteLine($"Promień (r): {radius:F2}");
            Console.WriteLine($"Pole powierzchni: {area:F2}");
            Console.WriteLine($"Obwód: {perimeter:F2}");
        }
    }
}
