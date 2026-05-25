using PKIS_Lab2;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Edition: Equals та GetHashCode ===");
        Edition ed1 = new Edition("Наука", new DateTime(2024, 1, 1), 1000);
        Edition ed2 = new Edition("Наука", new DateTime(2024, 1, 1), 1000);
        Console.WriteLine($"ReferenceEquals: {ReferenceEquals(ed1, ed2)}");
        Console.WriteLine($"ed1 == ed2: {ed1 == ed2}");
        Console.WriteLine($"HashCode ed1: {ed1.GetHashCode()}");
        Console.WriteLine($"HashCode ed2: {ed2.GetHashCode()}");
        Console.WriteLine();
        
        Console.WriteLine("=== try/catch: від'ємний тираж ===");
        try
        {
            Edition badEdition = new Edition("Тест", DateTime.Today, -5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
        Console.WriteLine();
        
        Console.WriteLine("=== Magazine: створення та виведення ===");
        Person p1 = new Person("Іван", "Петренко", new DateTime(1985, 5, 20));
        Person p2 = new Person("Оксана", "Коваль", new DateTime(1990, 8, 15));
        Person p3 = new Person("Микола", "Шевченко", new DateTime(1978, 1, 10));
        Person p4 = new Person("Ганна", "Мороз", new DateTime(1995, 3, 22));

        Article a1 = new Article(p1, "Квантові обчислення", 9.5);
        Article a2 = new Article(p2, "Штучний інтелект", 8.7);
        Article a3 = new Article(p3, "Майбутнє енергетики", 7.2);
        Article a4 = new Article(p4, "Квантова фізика та майбутнє", 6.5);

        Magazine mag = new Magazine("Наука і життя", Frequency.Monthly, new DateTime(2024, 3, 1), 5000);
        mag.AddArticles(a1, a2, a3, a4);
        mag.AddEditors(p1, p2); // p1 і p2 — редактори

        Console.WriteLine(mag.ToString());
        
        Console.WriteLine("=== EditionInfo ===");
        Console.WriteLine(mag.EditionInfo.ToString());
        Console.WriteLine();
        
        Console.WriteLine("=== DeepCopy ===");
        Magazine magCopy = (Magazine)mag.DeepCopy();
        mag.AddArticles(new Article(p3, "Нова стаття після копії", 5.0));
        Console.WriteLine("Оригінал після змін:");
        Console.WriteLine(mag.ToShortString());
        Console.WriteLine("Копія (не змінилась):");
        Console.WriteLine(magCopy.ToShortString());
        Console.WriteLine();
        
        Console.WriteLine("=== Статті з рейтингом > 7.5 ===");
        foreach (Article a in mag.ArticlesAboveRating(7.5))
            Console.WriteLine("  " + a.ToString());
        Console.WriteLine();
        
        Console.WriteLine("=== Статті з ключовим словом \"квант\" ===");
        foreach (Article a in mag.ArticlesWithKeyword("квант"))
            Console.WriteLine("  " + a.ToString());
        Console.WriteLine();
        
        Console.WriteLine("=== Статті, автори яких НЕ є редакторами (IEnumerable) ===");
        foreach (Article a in mag)
            Console.WriteLine("  " + a.ToString());
        Console.WriteLine();
        
        Console.WriteLine("=== Статті, автори яких є редакторами ===");
        foreach (Article a in mag.ArticlesByEditors())
            Console.WriteLine("  " + a.ToString());
        Console.WriteLine();
        
        Console.WriteLine("=== Редактори без статей у журналі ===");
        bool found = false;
        foreach (Person e in mag.EditorsWithoutArticles())
        {
            Console.WriteLine("  " + e.ToShortString());
            found = true;
        }
        if (!found) Console.WriteLine("  (усі редактори мають статті)");
    }
}