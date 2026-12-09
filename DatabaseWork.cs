using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace lab_5
{
    internal class DatabaseWork
    {
        public static DataBase Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"файл не найден: {path}");
            }
            if (!Path.GetExtension(path).Equals(".xls"))
            {
                throw new NotSupportedException("Поддерживается файл формата .xls.");
            }
            HSSFWorkbook workbook = null;
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                workbook = new HSSFWorkbook(fs);
            }

            var artistsSheet = FindSheet(workbook, "Художники")
                ?? throw new Exception("Не найден лист «Художники».");
            var stylesSheet = FindSheet(workbook, "Стиль")
                ?? throw new Exception("Не найден лист «Стили».");
            var paintingsSheet = FindSheet(workbook, "Картины")
                ?? throw new Exception("Не найден лист «Картины».");

            var db = new DataBase();
            db.Artists.AddRange(ReadArtists(artistsSheet));
            db.Styles.AddRange(ReadStyles(stylesSheet));
            db.Paintings.AddRange(ReadPaintings(paintingsSheet));
            return db;
        }

        public static void Save(string path, DataBase db)
        {
            if (!Path.GetExtension(path).Equals(".xls"))
                throw new NotSupportedException("Сохранение поддерживается в формате .xls.");

            using var workbook = new HSSFWorkbook();

            WriteArtists(workbook.CreateSheet("Художники"), db);
            WriteStyles(workbook.CreateSheet("Стили"), db);
            WritePaintings(workbook.CreateSheet("Картины"), db);

            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            workbook.Write(fs);
        }
        private static void WriteArtists(ISheet sheet, DataBase Db)
        {
            var header = sheet.CreateRow(0);
            header.CreateCell(0).SetCellValue("ID");
            header.CreateCell(1).SetCellValue("Имя");
            header.CreateCell(2).SetCellValue("Фамилия");

            int rowIndex = 1;

            foreach (var artist in Db.Artists)
            {
                var row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(artist.Id());
                row.CreateCell(1).SetCellValue(artist.Name());
                row.CreateCell(2).SetCellValue(artist.Surname());
            }
        }

        private static void WriteStyles(ISheet sheet, DataBase Db)
        {
            var header = sheet.CreateRow(0);
            header.CreateCell(0).SetCellValue("ID");
            header.CreateCell(1).SetCellValue("Название");

            int rowIndex = 1;

            foreach (var style in Db.Styles)
            {
                var row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(style.Id());
                row.CreateCell(1).SetCellValue(style.Name());
            }
        }

        private static void WritePaintings(ISheet sheet, DataBase Db)
        {
            var header = sheet.CreateRow(0);
            header.CreateCell(0).SetCellValue("ID");
            header.CreateCell(1).SetCellValue("Название");
            header.CreateCell(2).SetCellValue("ID Xудожника");
            header.CreateCell(3).SetCellValue("ID Cтиля");
            header.CreateCell(4).SetCellValue("Год");
            header.CreateCell(5).SetCellValue("Часть Эрмитажа");

            int rowIndex = 1;

            foreach (var painting in Db.Paintings)
            {
                var row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(painting.Id());
                row.CreateCell(1).SetCellValue(painting.Title());
                row.CreateCell(2).SetCellValue(painting.ArtistId());
                row.CreateCell(3).SetCellValue(painting.StyleId());
                row.CreateCell(4).SetCellValue(painting.Year());
                row.CreateCell(5).SetCellValue(painting.MuseumPart());
            }
        }
        public static void PrintDatabase(DataBase Db)
        {
            Console.WriteLine($"\nХудожники ({Db.Artists.Count}):");
            foreach (var a in Db.Artists)
                Console.WriteLine("  " + a);

            Console.WriteLine($"\nСтили ({Db.Styles.Count}):");
            foreach (var s in Db.Styles)
                Console.WriteLine("  " + s);

            Console.WriteLine($"\nКартины ({Db.Paintings.Count}):");
            foreach (var p in Db.Paintings)
                Console.WriteLine("  " + p);
        }

        private static int ParseInt(string text, string fieldName, int rowNumber)
        {
            int value = 0;
            if (text == "")
                return 0;

            if (text.Contains(" век") && int.TryParse(string.Join("", text.Where(c => char.IsDigit(c))), out value))
                return value*100;

            if (int.TryParse(text, out value))
                return value;

            if (double.TryParse(text, out double d))
                return (int)d;

            throw new Exception($"Не удалось прочитать поле «{fieldName}» в строке {rowNumber + 1}: «{text}».");
        }

        private static int FindHeaderRow(ISheet sheet)
        {
            int maxRow = Math.Min(sheet.LastRowNum, 20);
            int nonEmpty = 0;
            bool hasId = false;

            for (int r = 0; r <= maxRow; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                nonEmpty = 0;
                hasId = false;

                for (int c = 0; c < row.LastCellNum; c++)
                {
                    string text = GetCellString(row, c);
                    if (text.Length > 0) nonEmpty++;
                    if (text == "id") hasId = true;
                }

                if (hasId && nonEmpty >= 2)
                    return r;
            }

            return 0;
        }

        private static string GetCellString(IRow row, int column)
        {
            var cell = row.GetCell(column);
            if (row == null || column < 0) return "";
            if (cell == null) return "";
            return cell.ToString().Trim();
        }

        private static Dictionary<string, int> GetHeaders(ISheet sheet, int headerRow)
        {
            var headers = new Dictionary<string, int>();
            var row = sheet.GetRow(headerRow);

            if (row == null)
            {
                throw new Exception("Не удалось найти строку заголовков.");
            }

            string header = "";
            for (int c = 0; c < row.LastCellNum; c++)
            {
                header = GetCellString(row, c);

                if (!string.IsNullOrEmpty(header) && !headers.ContainsKey(header))
                    headers[header] = c;
            }

            return headers;
        }
        private static int GetColumn(Dictionary<string, int> map, string name)
        {
            foreach (var pair in map)
            {
                if (pair.Key.Contains(name))
                {
                    return pair.Value;
                }
            }
            throw new Exception($"Не найден столбец: {name}");
        }

        private static ISheet FindSheet(IWorkbook workbook, string name)
        {
            for (int i = 0; i < workbook.NumberOfSheets; i++)
            {
                var sheet = workbook.GetSheetAt(i);
                if (sheet.SheetName.Contains(name))
                    return sheet;
            }
            return null;
        }

        private static List<Artist> ReadArtists(ISheet sheet)
        {
            int headerRow = FindHeaderRow(sheet);
            var map = GetHeaders(sheet, headerRow);

            int idCol = GetColumn(map, "ID");
            int fioCol = GetColumn(map, "Имя");

            var result = new List<Artist>();

            for (int r = headerRow + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                string idText = GetCellString(row, idCol);
                if (string.IsNullOrWhiteSpace(idText)) continue;

                int id = ParseInt(idText, "ID Xудожника", r);

                string firstName = "";
                string lastName = "";

                string fio = GetCellString(row, fioCol);
                var parts = fio.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2)
                {
                    lastName = parts[0];
                    firstName = parts[1];
                }
                else if (parts.Length == 1)
                {
                    lastName = "";
                    firstName = parts[0];
                }
                else
                {
                    continue;
                }

                result.Add(new Artist(id, firstName, lastName));
            }

            return result;
        }
        private static List<Style> ReadStyles(ISheet sheet)
        {
            int headerRow = FindHeaderRow(sheet);
            var map = GetHeaders(sheet, headerRow);

            int idCol = GetColumn(map, "ID");
            int nameCol = GetColumn(map, "Название");

            var result = new List<Style>();

            for (int r = headerRow + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                string idText = GetCellString(row, idCol);
                if (string.IsNullOrWhiteSpace(idText)) continue;

                int id = ParseInt(idText, "ID", r);
                string name = GetCellString(row, nameCol);

                result.Add(new Style(id, name));
            }

            return result;
        }

        private static List<Painting> ReadPaintings(ISheet sheet)
        {
            int headerRow = FindHeaderRow(sheet);
            var map = GetHeaders(sheet, headerRow);

            int idCol = GetColumn(map, "ID");
            int titleCol = GetColumn(map, "Название");
            int artistIdCol = GetColumn(map, "ID Художника");
            int styleIdCol = GetColumn(map, "ID стиля");
            int yearCol = GetColumn(map, "Год");
            int partCol = GetColumn(map, "Часть эрмитажа");

            var result = new List<Painting>();

            for (int r = headerRow + 1; r <= sheet.LastRowNum; r++)
            {
                var row = sheet.GetRow(r);
                if (row == null) continue;

                string idText = GetCellString(row, idCol);
                if (string.IsNullOrWhiteSpace(idText)) continue;

                int id = ParseInt(idText, "ID", r);
                string title = GetCellString(row, titleCol);
                int artistId = ParseInt(GetCellString(row, artistIdCol), "ID Художника", r);
                int styleId = ParseInt(GetCellString(row, styleIdCol), "ID стиля", r);

                int year = ParseInt(GetCellString(row, yearCol), "Год", r);

                int part = ParseInt(GetCellString(row, partCol), "Часть эрмитажа", r);

                result.Add(new Painting(id, title, artistId, styleId, year, part));
            }

            return result;
        }


        public static void DeletePainting(int id, DataBase Db)
        {
            int index = Db.Paintings.FindIndex(x => x.Id() == id);
            if (index == -1)
                Console.WriteLine("Картина не найдена");
            else
                Db.Paintings.RemoveAt(index);
        }

        public static void DeleteArtist(int id, DataBase Db)
        {
            if (Db.Paintings.Any(p => p.ArtistId() == id))
            {
                Console.WriteLine("Нельзя удалить художника: с ним связаны картины.");
            }
            else
            {
                int index = Db.Artists.FindIndex(x => x.Id() == id);
                if (index == -1)
                    Console.WriteLine("Художник не найден");
                else
                    Db.Artists.RemoveAt(index);
            }
        }

        public static void DeleteStyle(int id, DataBase Db)
        {
            if (Db.Paintings.Any(p => p.StyleId() == id))
            {
                Console.WriteLine("Нельзя удалить стиль: с ним связаны картины.");
            }
            else
            {
                int index = Db.Styles.FindIndex(x => x.Id() == id);
                if (index == -1)
                    Console.WriteLine("Стиль не найден");
                else
                    Db.Styles.RemoveAt(index);
            }
        }

        public static Artist AddArtist(string firstName, string lastName, DataBase Db)
        {
            int id = Db.Artists.Count == 0 ? 1 : Db.Artists.Max(a => a.Id()) + 1;
            var artist = new Artist(id, firstName, lastName);
            Db.Artists.Add(artist);
            return artist;
        }

        public static Style AddStyle(string name, DataBase Db)
        {
            int id = Db.Styles.Count == 0 ? 1 : Db.Styles.Max(s => s.Id()) + 1;
            var style = new Style(id, name);
            Db.Styles.Add(style);
            return style;
        }

        public static Painting AddPainting(string title, int artistId, int styleId, int year, int part, DataBase Db)
        {
            if (!Db.Artists.Any(a => a.Id() == artistId))
                throw new InvalidOperationException($"Художник с ID={artistId} не найден.");

            if (!Db.Styles.Any(s => s.Id() == styleId))
                throw new InvalidOperationException($"Стиль с ID={styleId} не найден.");

            int id = Db.Paintings.Count == 0 ? 1 : Db.Paintings.Max(p => p.Id()) + 1;
            var painting = new Painting(id, title, artistId, styleId, year, part);
            Db.Paintings.Add(painting);
            return painting;
        }

        // Количество картин, находящихся во второй части Эрмитажа.
        public static int CountPaintingsInSecondPart(DataBase Db)
        {
            return Db.Paintings.Count(p => p.MuseumPart() == 2);
        }

        // Картины второй части + ФИО художника.
        public static List<string> PaintingsWithArtists(DataBase Db)
        {
            var query =
                from p in Db.Paintings
                join a in Db.Artists on p.ArtistId() equals a.Id()
                where p.MuseumPart() == 2
                orderby a.Surname(), a.Name(), p.Year()
                select $"{a.FullName()} — {p.Title()} ({p.Year()})";

            return query.ToList();
        }

        // Стиль + художник + картина для первой части Эрмитажа.
        public static List<string> PaintingsWithArtistsAndStyles(DataBase Db)
        {
            var query =
                from p in Db.Paintings
                join a in Db.Artists on p.ArtistId() equals a.Id()
                join s in Db.Styles on p.StyleId() equals s.Id()
                where p.MuseumPart() == 1
                orderby s.Name(), a.Surname(), a.Name(), p.Year()
                select $"{s.Name()} | {a.FullName()} | {p.Title()} ({p.Year()})";

            return query.ToList();
        }

        // Kоличество художников, у которых более 5 картин расположено во второй части Эрмитажа.
        public static int CountArtistsWithMoreThan5PaintingsInSecondPart(DataBase Db)
        {
            var query =
                from p in Db.Paintings
                join a in Db.Artists on p.ArtistId() equals a.Id()
                join s in Db.Styles on p.StyleId() equals s.Id()
                where p.MuseumPart() == 2
                group p by a into g
                where g.Count() > 5
                select g.Key;

            return query.Count();
        }

    }
}
