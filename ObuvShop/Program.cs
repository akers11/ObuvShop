using System;
using System.Diagnostics;
using System.Drawing;
using System.Text.RegularExpressions;


class SummerShoes
{
    public string Type { get; set; }
    // Тип обуви.
    public int Size { get; set; }
    // Размер обуви.
    public string Color { get; set; }
    // Цвет обуви.
    public string Price { get; set; }
    // Цена обуви.
    public string Articul { get; set; }
    // Артикул обуви.

    public SummerShoes(string type, int size, string color, string price, string articul)
    {
        Type = type;
        Size = size;
        Color = color;
        Price = price;
        Articul = articul;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"- \"{Type}\", размер: {Size}, цвет: {Color}, цена: {Price}, артикул: {Articul}");
        // Метод для вывода информации о летней обуви.
    }
}

class WinterShoes : SummerShoes
// Класс наследник.
{
    public string Warmer { get; set; }
    public WinterShoes(string type, int size, string color, string price, string articul, string warmer) : base(type, size, color, price, articul)
    {
        Warmer = warmer;
    }
    public WinterShoes(int size, string color, string price, string articul, string warmer) : base("Сапоги", size, color, price, articul)
    // Перегрузка конструктора.
    {
        Warmer = warmer;
    }

    public void ShowInfoWint()
    {
        Console.WriteLine($"- \"{Type}\", размер: {Size}, цвет: {Color}, цена: {Price}, артикул: {Articul}, утеплитель: {Warmer}");
        // Метод для вывода информации о зимней обуви.
    }
}

class ParcelAutomat
{
    public string Name { get; set; }
    // Название постомата.
    public string Street { get; set; }
    // Улица постомата.
    public int House { get; set; }
    // Дом постомата.

    public ParcelAutomat(string name, string street, int house)
    {
        Name = name;
        Street = street;
        House = house;
    }

    public void ShowInfoPA()
    {
        Console.WriteLine($"\"Постомат: {Name}\" находится по адресу {Street}, {House}");
        // Метод для вывода информации о магазине.
    }
}

class Catalog
{
    private List<SummerShoes> summershoes;
    // Каталог летней обуви.
    private List<WinterShoes> wintershoes;
    // Каталог зимней обуви.
    private List<ParcelAutomat> parcelautomats;
    // Список постоматов.

    public Catalog()
    {
        summershoes = new List<SummerShoes>();
        wintershoes = new List<WinterShoes>();
        parcelautomats = new List<ParcelAutomat>();
    }

    public void AddCatalogSS(SummerShoes summer)
    // Метод заполения каталога летней обуви.
    {
        summershoes.Add(summer);
    }

    public void AddCatalogWS(WinterShoes winter)
    // Метод заполнения каталога зимней обуви.
    {
        wintershoes.Add(winter);
    }
    public void AddCatalogPA(ParcelAutomat automat)
    // Метод заполнения списка постоматов.
    {
        parcelautomats.Add(automat);
    }

    public void RemoveSumSh(int index)
    // Метод удаления летней обуви.
    {
        summershoes.RemoveAt(index);
    }
    public void RemoveWintSh(int index)
    // Метод удаления зимней одежды.
    {
        wintershoes.RemoveAt(index);
    }
    public void RemoveParAut(int index)
    // Метод удаления постомата.
    {
        parcelautomats.RemoveAt(index);
    }

    public void ShowAllSummer()
    // Метод для вывода информации о летней обуви.
    {
        Console.WriteLine("Каталог летней обуви:");
        for (int i = 0; i < summershoes.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            summershoes[i].ShowInfo();
        }
    }
    public void ShowAllWinter()
    // Метод для вывода информации о зимней обуви.
    {
        Console.WriteLine("Каталог зимней обуви:");
        for (int i = 0; i < wintershoes.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            wintershoes[i].ShowInfoWint();
        }
    }
    public void ShowAllAutomats()
    // Метод для вывода информации о постоматах.
    {
        Console.WriteLine("Список постоматов:");
        for (int i = 0; i < parcelautomats.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            parcelautomats[i].ShowInfoPA();
        }
    }

    public void EditSummer(int index, string type, int size, string color, string price, string articul)
    // Метод изменения летней обуви.
    {
        summershoes[index] = new SummerShoes(type, size, color, price, articul);
    }

    public void EditWinter(int index, string type, int size, string color, string price, string articul, string warmer)
    // Метод изменения зимней обуви.
    {
        wintershoes[index] = new WinterShoes(type, size, color, price, articul, warmer);
    }

    public void EditAutomats(int index, string name, string street, int house)
    // Метод изменения постоматов.
    {
        parcelautomats[index] = new ParcelAutomat(name, street, house);
    }

    public void OrdersSm(int index, int indexp)
    // Метод для заказа летней обуви.
    {
        Console.WriteLine($"Заказ на обувь '{summershoes[index].Type}' {summershoes[index].Size} размера оформлен в {parcelautomats[indexp].Name}.");
    }
    public void OrdersWn(int index, int indexp)
    // Метод для заказа зимней обуви.
    {
        Console.WriteLine($"Заказ на обувь '{wintershoes[index].Type}' {wintershoes[index].Size} размера оформлен в {parcelautomats[indexp].Name}.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        static int ReadNaturalNumber()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number) || number <= 0)
            {
                Console.WriteLine("Ошибка! Введите натуральное число.");
            }
            return number;
        }

        string pattern = @"\s+";
        string target = " ";
        Regex regex = new Regex(pattern);
        Catalog catalog = new Catalog();
        // Создаение каталога.
        catalog.AddCatalogSS(new SummerShoes("Кроссовки", 39, "красный", "1300р", "1928"));
        catalog.AddCatalogSS(new SummerShoes("Сандалии", 42, "синий", "2200р", "2387"));
        catalog.AddCatalogSS(new SummerShoes("Кеды", 45, "зеленый", "3400р", "5482"));
        catalog.AddCatalogWS(new WinterShoes("Сапоги", 37, "синий", "6700р", "2945", "Мех"));
        catalog.AddCatalogWS(new WinterShoes(34, "черный", "4500", "3343р", "Шерсть"));
        catalog.AddCatalogWS(new WinterShoes("Ботинки", 36, "синий", "3200р", "5423", "Шерсть"));
        catalog.AddCatalogWS(new WinterShoes("Кроссовки", 38, "синий", "1200р", "6523", "Мех"));
        catalog.AddCatalogPA(new ParcelAutomat("OnePost", "ул. Мира", 23));
        catalog.AddCatalogPA(new ParcelAutomat("TwoPost", "ул. Летная", 58));
        catalog.AddCatalogPA(new ParcelAutomat("ThreePost", "ул. Гоголя", 72));
        catalog.AddCatalogPA(new ParcelAutomat("FourPost", "ул. Пушкина", 7));

        while (true)
        {
            Console.WriteLine("\nВыберите действие:\n1. Добавить обувь / постомат\n2. Удалить обувь / постомат" +
            "\n3. Показать весь каталог\n4. Редактировать обувь / постомат\n5. Сформировать заказ\n6. Выход");
            int choice = ReadNaturalNumber();
            switch (choice)
            {
                case 1:
                    {
                        Console.WriteLine("Что требуется добавить?\n1. Летняя обувь\n2. Зимняя обувь\n3. Постомат");
                        int d = ReadNaturalNumber();
                        if (d == 1)
                        {
                            Console.Write("Введите тип летней обуви: ");
                            string type = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите размер: ");
                            int size = ReadNaturalNumber();
                            Console.Write("Введите цвет: ");
                            string color = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите цену: ");
                            string price = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите артикул: ");
                            string articul = regex.Replace(Console.ReadLine(), target);


                            catalog.AddCatalogSS(new SummerShoes(type, size, color, price, articul));
                            Console.WriteLine("Добавление выполнено успешно");
                        }
                        else if (d == 2)
                        {
                            Console.Write("Введите тип зимней обуви: ");
                            string type = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите размер: ");
                            int size = ReadNaturalNumber();
                            Console.Write("Введите цвет: ");
                            string color = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите цену: ");
                            string price = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите артикул: ");
                            string articul = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите утеплитель:");
                            string warmer = regex.Replace(Console.ReadLine(), target);

                            catalog.AddCatalogWS(new WinterShoes(type, size, color, price, articul, warmer));
                            Console.WriteLine("Добавление выполнено успешно");
                        }
                        else if (d == 3)
                        {
                            Console.Write("Введите название постомата: ");
                            string name = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите улицу: ");
                            string street = Console.ReadLine();
                            Console.Write("Введите номер дома:");
                            int house = ReadNaturalNumber();

                            catalog.AddCatalogPA(new ParcelAutomat(name, street, house));
                            Console.WriteLine("Добавление выполнено успешно");
                        }

                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Что требуется удалить?\n1. Постомат\n2. Летняя обувь\n3. Зимняя обувь");
                        int a = ReadNaturalNumber();
                        if (a == 1)
                        {
                            catalog.ShowAllAutomats();
                            Console.Write("Введите номер постомата, который нужно удалить: ");
                            int index = ReadNaturalNumber() - 1;

                            catalog.RemoveParAut(index);
                            Console.WriteLine($"Постомат под номером {index + 1} удален");

                        }
                        else if (a == 2)
                        {
                            catalog.ShowAllSummer();
                            Console.Write("Введите номер летней обуви, которую нужно удалить: ");
                            int index = ReadNaturalNumber() - 1;

                            catalog.RemoveSumSh(index);
                            Console.WriteLine($"Летняя обувь под номером {index + 1} удалена");
                        }
                        else if (a == 3)
                        {
                            catalog.ShowAllWinter();
                            Console.Write("Введите номер зимней обуви, которую нужно удалить: ");
                            int index = ReadNaturalNumber() - 1;

                            catalog.RemoveWintSh(index);
                            Console.WriteLine($"Зимняя обувь под номером {index + 1} удалена");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор");
                        }
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("1. Список постоматов\n2. Каталог летней обуви\n3. Каталог зимней обуви\nВыберите действие:");
                        int n = ReadNaturalNumber();
                        if (n == 1)
                        {
                            catalog.ShowAllAutomats();
                        }
                        else if (n == 2)
                        {
                            catalog.ShowAllSummer();
                        }
                        else if (n == 3)
                        {
                            catalog.ShowAllWinter();
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор");
                        }

                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("Что требуется изменить?\n1. Постомат\n2. Летняя обувь\n3. Зимняя обувь");
                        int b = ReadNaturalNumber();
                        if (b == 1)
                        {
                            catalog.ShowAllAutomats();
                            Console.Write("Введите номер постомата, который нужно отредактировать: ");
                            int index = ReadNaturalNumber() - 1;
                            Console.Write("Введите новое название поостомата: ");
                            string name = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новую улицу: ");
                            string street = Console.ReadLine();
                            Console.Write("Введите новый номер дома: ");
                            int house = ReadNaturalNumber();

                            catalog.EditAutomats(index, name, street, house);
                            Console.WriteLine($"Постомат под номером {index + 1} отредактирован");
                        }
                        else if (b == 2)
                        {
                            catalog.ShowAllSummer();
                            Console.Write("Введите номер летней обуви, которую нужно отредактировать: ");
                            int index = ReadNaturalNumber() - 1;

                            Console.Write("Введите новый тип летней обуви: ");
                            string type = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новый размер: ");
                            int size = ReadNaturalNumber();
                            Console.Write("Введите цвет: ");
                            string color = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новую цену: ");
                            string price = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новый артикул:");
                            string articul = regex.Replace(Console.ReadLine(), target);

                            catalog.EditSummer(index, type, size, color, price, articul);
                            Console.WriteLine($"Летняя обувь под номером {index + 1} отредактирована");
                        }
                        else if (b == 3)
                        {
                            catalog.ShowAllWinter();
                            Console.Write("Введите номер зимней обуви, которую нужно отредактировать: ");
                            int index = ReadNaturalNumber() - 1;

                            Console.Write("Введите новый тип зимней обуви: ");
                            string type = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новый размер: ");
                            int size = ReadNaturalNumber();
                            Console.Write("Введите цвет: ");
                            string color = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новую цену: ");
                            string price = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новый артикул:");
                            string articul = regex.Replace(Console.ReadLine(), target);
                            Console.Write("Введите новый утеплитель:");
                            string warmer = regex.Replace(Console.ReadLine(), target);

                            catalog.EditWinter(index, type, size, color, price, articul, warmer);
                            Console.WriteLine($"Зимняя обувь под номером {index + 1} отредактирована");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор");
                        }
                        break;
                    }
                case 5:
                    {
                        Console.WriteLine("Что необходимо заказать?\n1. Летняя обувь\n2. Зимняя обувь");
                        int n = ReadNaturalNumber();
                        if (n == 1)
                        {
                            catalog.ShowAllSummer();
                            Console.Write("Выберите товар: ");
                            int index = ReadNaturalNumber() - 1;

                            catalog.ShowAllAutomats();
                            Console.Write("Выберите постомат: ");
                            int indexp = ReadNaturalNumber() - 1;

                            catalog.OrdersSm(index, indexp);
                        }
                        else if (n == 2)
                        {
                            catalog.ShowAllWinter();
                            Console.Write("Выберите товар: ");
                            int index = ReadNaturalNumber() - 1;

                            catalog.ShowAllAutomats();
                            Console.Write("Выберите постомат: ");
                            int indexp = ReadNaturalNumber() - 1;

                            catalog.OrdersWn(index, indexp);
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор");
                        }
                        break;
                    }
                case 6:
                    {
                        return;
                    }
                default:
                    {
                        Console.WriteLine("Неверный выбор");
                        break;
                    }
            }
        }
    }
}
