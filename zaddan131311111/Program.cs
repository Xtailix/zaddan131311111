using System.Text;

Console.Write("Введите количество контактов: ");
int n = int.Parse(Console.ReadLine());

string filePath = "contacts.csv";

using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
{
    // Записываем заголовки
    writer.WriteLine("name;contact");

    for (int i = 0; i < n; i++)
    {
        Console.WriteLine($"\nКонтакт №{i + 1}:");
        Console.Write("Введите имя: ");
        string name = Console.ReadLine();

        Console.Write("Введите контакт (телефон, email и т.д.): ");
        string contact = Console.ReadLine();

        writer.WriteLine($"{name};{contact}");
    }
}

Console.WriteLine($"\nДанные успешно сохранены в файл {filePath}");