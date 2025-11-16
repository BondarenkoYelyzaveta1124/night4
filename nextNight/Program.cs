using System;
using System.Globalization;
using System.Linq;

class Article
{
    public string Name { get; set; }
    public string Store { get; set; }
    public decimal Price { get; set; }
    public Article()
    {
        this.Name = "Box";
        this.Store = "Surprise shop";
        this.Price = 7m;
    }
    public Article(string name)
    {
        this.Name = name;
        this.Store = "Book shop";
        this.Price = 10m;
    }
    public Article(string name, string store, decimal price)
    {
        this.Name = name;
        this.Store = store;
        this.Price = price;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Назва: {Name}");
        Console.WriteLine($"Магазин: {Store}");
        Console.WriteLine($"Вартiсть: {Price.ToString("N2", CultureInfo.InvariantCulture)} USD");
    }
    public string GetProductDetails()
    {
        return $"Товар: {Name}, Магазин: {Store}, Вартiсть: {Price.ToString("N2", CultureInfo.InvariantCulture)} USD";
    }
}
class Store
{
    private Article[] articles;
    public Store(int capacity)
    {
        if (capacity <= 0) capacity = 10;
        articles = new Article[capacity];
    }
    public string this[int index]
    {
        get
        {
            if (index >= 0 && index < articles.Length && articles[index] != null) 
                return articles[index].GetProductDetails();
            else 
                return "Товар за вказаним iндексом не знайдено.";
        }
    }
    public string this[string name]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(name)) return "Порожня назва.";
            for (int i = 0; i < articles.Length; i++)
            {
                if (articles[i] != null && articles[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    return articles[i].GetProductDetails();
                }
            }
            return $"Товар з назвою '{name}' не знайдено.";
        }
    }
    public void SetArticle(int index, Article newArticle)
    {
        if (index < 0 || index >= articles.Length)
        {
            Console.WriteLine($"\nIндекс {index} виходить за межi дiапазону.");
            return;
        }
        if (articles[index] == null)
        {
            articles[index] = newArticle;
            Console.WriteLine($"\nНовий товар додано за iндексом {index}.");
        }
        else
        {
            articles[index] = newArticle;
            Console.WriteLine($"\nТовар за iндексом {index} замiнено.");
        }
    }
    public void DisplayAllArticles()
    {
        Console.WriteLine("\nАсортимент магазину:");
        for (int i = 0; i < articles.Length; i++)
        {
            if (articles[i] != null)
                Console.WriteLine($"[{i}] {articles[i].GetProductDetails()}");
            else
                Console.WriteLine($"[{i}] (порожньо)");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        Article item1 = new Article("Book 'C# for beginner'");
        Console.WriteLine("Конструктор 1:");
        item1.DisplayInfo();

        Article item2 = new Article("Game mouse", "TechnoMarket", 459m);
        Console.WriteLine("\nКонструктор 2:");
        item2.DisplayInfo();

        Article item3 = new Article();
        Console.WriteLine("\nОб'єкт за замовчуванням:");
        item3.DisplayInfo();

        Article zenbook = new Article("Ноутбук ZenBook", "ЕлектроСвiт", 28500.50m);
        Console.WriteLine("\nДеталi GetProductDetails");
        Console.WriteLine(zenbook.GetProductDetails());

        Article headphones = new Article("Навушники Pro", "ЕлектроСвiт", 1999m);
        Article tablet = new Article("Планшет Mini", "СвiтЕлектроніки", 12000m);

        Store myStore = new Store(3);
        myStore.SetArticle(0, item1);
        myStore.SetArticle(1, item2);
        myStore.SetArticle(2, tablet);

        myStore.DisplayAllArticles();

        Console.WriteLine("\nIндексатор за iндексом [1]");
        Console.WriteLine(myStore[1]);

        Console.WriteLine("\nIндексатор зa назвою");
        Console.WriteLine(myStore["Планшет Mini"]);

        Console.WriteLine("\nЗмiни товару за iндексом 1");
        myStore.SetArticle(1, headphones);
        myStore.DisplayAllArticles();
        
        Console.WriteLine("\nДодати новий товар? (y/n)");
        if (Console.ReadLine().Trim().ToLower() == "y")
        {
            Console.Write("Введiть iндекс (0..3): ");
            int idx = int.Parse(Console.ReadLine());
            Console.Write("Назва: ");
            string nm = Console.ReadLine();
            Console.Write("Магазин: ");
            string st = Console.ReadLine();
            Console.Write("Цiна: ");
            decimal pr = decimal.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            var newArt = new Article(nm, st, pr);
            myStore.SetArticle(idx, newArt);
            myStore.DisplayAllArticles();
        }
    }
}
