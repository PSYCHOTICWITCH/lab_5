using System.Text;
namespace lab_5
{
    internal class Program
    {
        private static void Main()
        {
            int option = 1;
            DataBase dataBase = new();
            string defaultPath = "";
            while (option != 0)
            {
                Console.WriteLine("1. Загрузить БД из Excel");
                Console.WriteLine("2. Просмотреть БД");
                Console.WriteLine("3. Удалить элемент по ключу");
                Console.WriteLine("4. Добавить элемент");
                Console.WriteLine("5. Запрос 1: одна таблица, одно значение");
                Console.WriteLine("6. Запрос 2: две таблицы, перечень");
                Console.WriteLine("7. Запрос 3: три таблицы, перечень");
                Console.WriteLine("8. Запрос 4: три таблицы, одно значение");
                Console.WriteLine("9. Сохранить изменения в Excel");
                Console.WriteLine("0. Выход");
                Console.WriteLine("Введите номер задания (1 - 9) или 0 для выхода.");
                while (!int.TryParse(Console.ReadLine(), out option) || option < 0 || option > 9)
                {
                    Console.WriteLine("Неверный ввод. Введите число от 0 до 5.");
                }

                switch (option)
                {
                    case 1:
                        Console.Write("Введите путь к файлу excel");
                        string path = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(path))
                        {
                            Console.WriteLine("Путь к файлу не был введен.");
                        }
                        else
                        {
                            defaultPath = path;
                            dataBase = DatabaseWork.Load(path);
                            Console.WriteLine("База данных загружена.");
                        }
                        break;

                    case 2:
                        if (dataBase.Exists())
                        {
                            DatabaseWork.PrintDatabase(dataBase);
                        }
                        else
                        {
                            Console.WriteLine("База данных не загружена.");
                        }
                        break;

                    case 3:
                        if (dataBase.Exists())
                        {
                            int internalOption = 0;
                            int number = 0;
                            Console.WriteLine("Что требуется удалить?");
                            Console.WriteLine("1. Стиль");
                            Console.WriteLine("2. Художника");
                            Console.WriteLine("3. Картину");
                            while (!int.TryParse(Console.ReadLine(), out internalOption) || internalOption < 1 || internalOption > 3)
                            {
                                Console.WriteLine("Неверный ввод. Введите число от 1 до 3.");
                            }
                            Console.Write("Введите ID элемента");
                            while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
                            {
                                Console.WriteLine($"Неверный ввод.");
                            }
                            switch (internalOption)
                            {
                                case 1:
                                    DatabaseWork.DeleteStyle(number, dataBase);
                                    break;
                                case 2:
                                    DatabaseWork.DeleteArtist(number, dataBase);
                                    break;
                                case 3:
                                    DatabaseWork.DeletePainting(number, dataBase);
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("База данных не загружена.");
                        }
                        break;

                    case 4:
                        if (dataBase.Exists())
                        {
                            int internalOption = 0;
                            int number = 0;
                            Console.WriteLine("Что требуется добавить?");
                            Console.WriteLine("1. Стиль");
                            Console.WriteLine("2. Художника");
                            Console.WriteLine("3. Картину");
                            while (!int.TryParse(Console.ReadLine(), out internalOption) || internalOption < 1 || internalOption > 3)
                            {
                                Console.WriteLine("Неверный ввод. Введите число от 1 до 3.");
                            }
                            
                            switch (internalOption)
                            {
                                case 1:
                                    string name = "";
                                    Console.WriteLine("Введите название стиля.");
                                    while (string.IsNullOrWhiteSpace(name))
                                    {
                                        name = Console.ReadLine();
                                    }
                                    DatabaseWork.AddStyle(name, dataBase);
                                    break;
                                case 2:
                                    string firstName = "";
                                    string lastName = "";
                                    Console.WriteLine("Введите имя художника.");
                                    while (string.IsNullOrWhiteSpace(firstName))
                                    {
                                        firstName = Console.ReadLine();
                                    }
                                    Console.WriteLine("Введите фамилию художника.");
                                    while (string.IsNullOrWhiteSpace(lastName))
                                    {
                                        lastName = Console.ReadLine();
                                    }
                                    DatabaseWork.AddArtist(firstName, lastName, dataBase);
                                    break;
                                case 3:
                                    string title = "";
                                    int artistId = 0;
                                    int styleId = 0;
                                    int year = 0;
                                    int part = 0;
                                    
                                    Console.WriteLine("Введите название картины.");
                                    while (string.IsNullOrWhiteSpace(title))
                                    {
                                        title = Console.ReadLine();
                                    }
                                    Console.WriteLine("Введите ID художника.");
                                    while (!int.TryParse(Console.ReadLine(), out artistId) || artistId < 0)
                                    {
                                        Console.WriteLine("Неверный ввод. Введите положительное число.");
                                    }
                                    Console.WriteLine("Введите ID стиля.");
                                    while (!int.TryParse(Console.ReadLine(), out styleId) || styleId < 0)
                                    {
                                        Console.WriteLine("Неверный ввод. Введите положительное число.");
                                    }
                                    Console.WriteLine("Введите год.");
                                    while (!int.TryParse(Console.ReadLine(), out year) || year < 0)
                                    {
                                        Console.WriteLine("Неверный ввод. Введите положительное число.");
                                    }
                                    Console.WriteLine("Введите номер части Эрмитажа.");
                                    while (!int.TryParse(Console.ReadLine(), out part) || part < 0)
                                    {
                                        Console.WriteLine("Неверный ввод. Введите положительное число.");
                                    }
                                    DatabaseWork.AddPainting(title, artistId, styleId, year, part, dataBase);
                                    break;
                            }
                            Console.WriteLine("Элемент добавлен.");
                        }
                        else
                        {
                            Console.WriteLine("База данных не загружена.");
                        }
                        break;

                    case 5:
                        Console.WriteLine($"Картин во второй части Эрмитажа: {DatabaseWork.CountPaintingsInSecondPart(dataBase)}");
                        break;

                    case 6:
                        MenuClass.PrintList("Картины второй части и их художники", DatabaseWork.PaintingsWithArtists(dataBase));
                        break;

                    case 7:
                        MenuClass.PrintList("Стиль | художник | картина", DatabaseWork.PaintingsWithArtistsAndStyles(dataBase));
                        break;

                    case 8:
                        Console.WriteLine($"Художников с более чем 5 картинами во второй части: {DatabaseWork.CountArtistsWithMoreThan5PaintingsInSecondPart(dataBase)}");
                        break;

                    case 9:
                        Console.Write($"Путь для сохранения (Enter — {defaultPath}): ");
                        string savePath = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(savePath))
                            savePath = defaultPath;

                        DatabaseWork.Save(savePath, dataBase);
                        defaultPath = savePath;
                        Console.WriteLine("Изменения сохранены.");
                        break;

                    case 0:
                        Console.WriteLine("Завершение работы программы");
                        return;

                    default:
                        Console.WriteLine("Неверный ввод.");
                        break;
                }
            }
        }
    }
}