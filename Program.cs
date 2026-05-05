//Task 6

using System;

public class Product
{
    private string _name;
    private int _quantity;
    private decimal _price;

    public string Name
    {
        get => _name;
        set => _name = value;
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Кількість товару не може бути від’ємною.");
            }
            _quantity = value;
        }
    }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Ціна не може бути від’ємною.");
            }
            _price = value;
        }
    }

    public Product(string name, int quantity, decimal price)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
    }

    // --- Перевантаження операторів + та - (зміна кількості) ---
    public static Product operator +(Product p, int amount)
    {
        return new Product(p.Name, p.Quantity + amount, p.Price);
    }

    public static Product operator -(Product p, int amount)
    {
        return new Product(p.Name, p.Quantity - amount, p.Price);
    }

    // --- Перевантаження == та != (порівняння за ціною) ---
    public static bool operator ==(Product p1, Product p2)
    {
        if (ReferenceEquals(p1, p2)) return true;
        if (p1 is null || p2 is null) return false;
        return p1.Price == p2.Price;
    }

    public static bool operator !=(Product p1, Product p2)
    {
        return !(p1 == p2);
    }

    // --- Перевантаження > та < (порівняння за кількістю) ---
    public static bool operator >(Product p1, Product p2)
    {
        return p1.Quantity > p2.Quantity;
    }

    public static bool operator <(Product p1, Product p2)
    {
        return p1.Quantity < p2.Quantity;
    }

    public override bool Equals(object obj)
    {
        if (obj is Product p) return this == p;
        return false;
    }

    public override int GetHashCode() => Price.GetHashCode();

    public override string ToString()
    {
        return $"{Name}: {Quantity} шт. по {Price} грн";
    }
}

namespace Reaload_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Створення об'єктів
                Product apple = new Product("Яблуко", 50, 25.50m);
                Product pear = new Product("Груша", 30, 45.00m);
                Product cheapPear = new Product("Дешева груша", 10, 25.50m);

                Console.WriteLine("--- Початкові дані ---");
                Console.WriteLine(apple);
                Console.WriteLine(pear);

                // Тест операторів + та -
                Console.WriteLine("\n--- Зміна кількості ---");
                apple = apple + 10;
                Console.WriteLine($"Додали 10 яблук: {apple.Quantity} шт.");

                apple = apple - 5;
                Console.WriteLine($"Відняли 5 яблук: {apple.Quantity} шт.");

                // Тест порівняння за ціною (==)
                Console.WriteLine("\n--- Порівняння ціни ---");
                Console.WriteLine($"Яблуко та Дешева груша мають однакову ціну? {apple == cheapPear}");
                Console.WriteLine($"Яблуко та Груша мають однакову ціну? {apple == pear}");

                // Тест порівняння за кількістю (> <)
                Console.WriteLine("\n--- Порівняння кількості ---");
                if (apple > pear)
                {
                    Console.WriteLine("Яблук на складі більше, ніж груш.");
                }

                // Тест валідації (спроба зробити від'ємну кількість)
                Console.WriteLine("\n--- Тест помилки ---");
                apple = apple - 100;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Обробка виключення: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}