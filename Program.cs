// Probe.Run();

// === ОСНОВНОЙ ПРОЕКТ: ГИЛЬДИЯ ГЕРОЕВ ===
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

// === ЛИЧНЫЙ ПРОЕКТ: БИБЛИОТЕКА (ЭТАП 13) ===
Console.WriteLine("\n=== БИБЛИОТЕКА: СПИСОК КНИГ ===");
Book book1 = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("1984", "Джордж Оруэлл", 1949, 328);
Book book3 = new Book("Ведьмак: Последнее желание", "Анджей Сапковский", 1993, 320);

List<Book> books = new List<Book>();
books.Add(book1);
books.Add(book2);
books.Add(book3);

// Добавляем четвёртую книгу одной строкой
books.Add(new Book("Война и мир", "Лев Толстой", 1869, 1300));

Console.WriteLine($"Всего книг в каталоге: {books.Count}");
if (books.Count > 0) {
    Console.WriteLine($"Первая книга: {books[0].Title}");
    Console.WriteLine($"Последняя книга: {books[books.Count - 1].Title}");
}

Console.WriteLine();
foreach (Book book in books) {
    Console.WriteLine(book.GetBookInfo());
}

// Подсчёт объёмных книг (от 400 страниц)
int bigBooksCount = 0;
foreach (Book book in books) {
    if (book.Pages >= 400) {
        bigBooksCount++;
    }
}
Console.WriteLine($"\nОбъёмных книг (от 400 стр.): {bigBooksCount}");

// Проверка ссылки: меняем состояние первой книги через переменную и смотрим через список
book1.BorrowBook();
Console.WriteLine($"Статус первой книги через список после выдачи: {books[0].GetBookInfo()}");
