# Соколова Мария Ит-1 Лабораторная №5
# Описание
В файле LR5-var11.xls приведён фрагмент базы данных «Эрмитаж». База данных состоит из трёх таблиц. Таблица «Художники» содержит данные о именах и фамилиях мастеров. Таблица «Стили» содержит данные о стилях живописи. Таблица «Картины» содержит записи о картинах, расположенных в Эрмитаже, а также информацию о художниках и стилях. Поле Год содержит даты создания картин, а поле Часть Эрмитажа содержит информацию о частях музея в которых расположены картины. 
## Задача 1
### Текст задачи
Чтение базы данных из Excel
### Алгоритм решения
Чтение базы:
1. Проверить File.Exists(path) → иначе FileNotFoundException.
2. Проверить Path.GetExtension(path) == ".xls" → иначе NotSupportedException.
3. Открыть поток, создать HSSFWorkbook.
4. FindSheet(workbook, "Художники" / "Стиль" / "Картины") — поиск по Contains, иначе Exception.
5. ReadArtists / ReadStyles / ReadPaintings → заполнить db.Artists, db.Styles, db.Paintings.
6. Вернуть db.

Чтение листа:
1. FindHeaderRow — в первых 21 строке ищет строку с ячейкой id и ≥2 непустыми ячейками (иначе строка 0).
2. GetHeaders → Dictionary<заголовок, индекс колонки>.
3. GetColumn(map, "…") — поиск колонки по Contains, иначе Exception.
4. Цикл по строкам от headerRow+1 до LastRowNum: пропуск null-строк и строк с пустым id; числовые поля — через ParseInt; ФИО в «Художники» — Split(',') (2 части: Фамилия, Имя → только Имя).
5. Собрать List<T>.
### Тестирование
<img width="738" height="47" alt="{A2A13C76-5DB5-4495-894A-9EB0622E82F5}" src="https://github.com/user-attachments/assets/6b4da870-3ac8-40b2-a94d-a67cf790f455" />

## Задача 2
### Текст задачи
Просмотр базы данных
### Алгоритм решения
1. Вывести db.Artists.Count и построчно каждый Artist (через ToString()).
2. То же для db.Styles.
3. То же для db.Paintings.
### Тестирование
<img width="357" height="166" alt="{5E5E448E-091F-4EA0-B4DC-94BE18DF9241}" src="https://github.com/user-attachments/assets/4c9657e2-18de-4aaa-ad89-78943d096464" />
<img width="276" height="179" alt="{C06F5279-1EAB-46EA-88AB-4E2B6229DC17}" src="https://github.com/user-attachments/assets/ccdfcae2-9d5f-40ce-98a6-2b46c1159e64" />
<img width="1082" height="123" alt="{F125DCE6-A0C2-4A9F-9B93-2BB2F5AE652D}" src="https://github.com/user-attachments/assets/39866566-d415-4221-a35f-d3e8f970d975" />

## Задача 3
### Текст задачи
Удаление элементов по ключу
### Алгоритм решения
1. Для Artist/Style — сначала проверить ссылочную целостность: db.Paintings.Any(p => p.ArtistId() == id) / p.StyleId() == id. Если есть связи — сообщение «Нельзя удалить…» и выход.
2. FindIndex(x => x.Id() == id). Если -1 — «Не найден».
3. Иначе RemoveAt(index).
### Тестирование
<img width="222" height="122" alt="{D582FE45-EFDA-4FBC-B5AE-2C1552D26C7F}" src="https://github.com/user-attachments/assets/3eb07eda-fb53-4b09-95c1-1f2d971246da" />
<img width="1097" height="103" alt="{5ECBB467-87A8-4939-A35E-2255F757056C}" src="https://github.com/user-attachments/assets/f49cf850-131e-43ec-bd5e-0927af01e654" />

## Задача 4
### Текст задачи
Добавление элементов
### Алгоритм решения
1. Новый id = Max(Id) + 1 (или 1, если коллекция пуста).
2. Для AddPainting — сначала валидация внешних ключей: db.Artists.Any(a => a.Id() == artistId) и db.Styles.Any(...), иначе InvalidOperationException.
3. Создать объект, Add в коллекцию, вернуть его.
### Тестирование
<img width="391" height="331" alt="{50729676-A5D7-4018-A57D-310C7D8637CD}" src="https://github.com/user-attachments/assets/5dd4c703-c00c-4317-9524-8b854a0a53f3" />
<img width="873" height="94" alt="{E1B9DFF1-C333-44FC-AF11-1D0C85CD89CF}" src="https://github.com/user-attachments/assets/bb3d4b68-c187-49a9-ad53-b4be0105939c" />

## Задача 5
### Текст задачи
Вывести количество картин во второй части Эрмитажа
### Алгоритм решения
1. Взять Db.Paintings (все картины).
2. Отфильтровать предикатом p.MuseumPart() == 2 — оставить только картины второй части.
3. Посчитать количество оставшихся элементов через Count().
4. Вернуть int.
### Тестирование
<img width="343" height="27" alt="{1F832077-E635-4501-8B08-FDA1DA430557}" src="https://github.com/user-attachments/assets/fdc750fe-b855-4681-8810-8f94d13a8b51" />

## Задача 6
### Текст задачи
Вывести картины второй части + ФИО художника
### Алгоритм решения
1. Источник — Db.Paintings (p).
2. join с Db.Artists (a) по условию p.ArtistId() == a.Id() — внутреннее соединение: картины без совпадающего художника отбрасываются.
3. Фильтр where p.MuseumPart() == 2 — только вторая часть.
4. Сортировка orderby a.Surname(), a.Name(), p.Year():
5. Проекция select $"{a.FullName()} — {p.Title()} ({p.Year()})" — строка «ФИО — Название (Год)».
6. Материализовать ToList() и вернуть.
### Тестирование
<img width="1073" height="228" alt="{BA63D925-9C01-4F9B-9FEE-39A493D165B5}" src="https://github.com/user-attachments/assets/1ef8a850-f5b7-44f7-8eb3-3b5aebfd5dc3" />

## Задача 7
Вывести стиль, художника, картину для первой части
### Алгоритм решения
1. Источник — Db.Paintings (p).
2. Первый join с Db.Artists (a) по p.ArtistId() == a.Id().
3. Второй join с Db.Styles (s) по p.StyleId() == s.Id().
4. Фильтр where p.MuseumPart() == 1 — только первая часть.
5. Сортировка orderby s.Name(), a.Surname(), a.Name(), p.Year():
6. Проекция select $"{s.Name()} | {a.FullName()} | {p.Title()} ({p.Year()})".
7. ToList() → вернуть.
### Тестирование
<img width="711" height="206" alt="{E88E4829-9E30-4C7A-A631-D18B4EB63D15}" src="https://github.com/user-attachments/assets/d805ff4d-7beb-4962-9235-d806997d23bd" />

## Задача 8
### Текст задачи
Сколько художников имеют >5 картин во второй части
### Алгоритм решения
1. Источник — Db.Paintings (p).
2.join с Db.Artists (a) по p.ArtistId() == a.Id().
3. join с Db.Styles (s) по p.StyleId() == s.Id().
4. Фильтр where p.MuseumPart() == 2 — только картины второй части.
5. group p by a into g — сгруппировать картины по художнику (a — ключ группы; сравнение идёт по Equals/GetHashCode объекта Artist).
6. where g.Count() > 5 — оставить только группы, где картин строго больше пяти.
7. select g.Key — спроецировать каждую подходящую группу в её ключ (художника).
8. query.Count() — посчитать количество таких художников, вернуть int.
### Тестирование
<img width="505" height="27" alt="{E0B581E7-6A16-4897-AD0D-A2E2D3F32EB8}" src="https://github.com/user-attachments/assets/725814f0-9b13-4c8c-bf73-6d2d777c5d5a" />

## Задача 9
### Текст задачи
Сохранение изменений в Excel
### Алгоритм решения
1. Проверить расширение .xls.
2. Создать HSSFWorkbook, три листа: «Художники», «Стили», «Картины».
3. WriteArtists / WriteStyles / WritePaintings — шапка + по строке на объект, порядок колонок соответствует Read*.
4. workbook.Write(fs) через FileStream в режиме Create.
### Тестирование
<img width="948" height="206" alt="{844A4BA4-80EA-481C-87C4-10DC0A3D7700}" src="https://github.com/user-attachments/assets/01ff2517-6919-4054-9c06-72d1fb87064c" />
<img width="865" height="137" alt="{2E56A21F-0BE5-45CC-8A28-133C1945522C}" src="https://github.com/user-attachments/assets/5ae25204-12d3-456d-80c3-9b6428d88d23" />
