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
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
} else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

// === ЛИЧНЫЙ ПРОЕКТ: БИБЛИОТЕКА (ЭТАП 12) ===
Console.WriteLine("\n=== БИБЛИОТЕКА: ПРОВЕРКА ЗАКРЫТОГО КАТАЛОГА ===");
Library library = new Library("Городская библиотека");
Book book1 = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("1984", "Джордж Оруэлл", 1949, 328);
Book book3 = new Book("Война и мир", "Лев Толстой", 1869, 1300);

Console.WriteLine($"Добавлена первая книга: {library.AddBook(book1)}");
Console.WriteLine($"Добавлена вторая книга: {library.AddBook(book2)}");
Console.WriteLine($"Добавлена третья книга: {library.AddBook(book3)}");
Console.WriteLine($"Повтор с пробелами «  1984  » принят: {library.AddBook(new Book("  1984  ", "Джордж Оруэлл", 1949, 328))}");
Console.WriteLine($"Всего книг до удаления: {library.BooksCount}");

Book? foundBook = library.FindBookByTitle(" мастер и маргарита ");
if (foundBook != null) {
    foundBook.BorrowBook();
    Console.WriteLine($"Найдена и выдана: {foundBook.GetBookInfo()}");
}

Book? missingBook = library.FindBookByTitle("Гарри Поттер");
if (missingBook == null) {
    Console.WriteLine("Книга «Гарри Поттер» не найдена (вернулся null).");
}

Console.WriteLine($"Доступных книг сейчас: {library.CountAvailableBooks()}");
Console.WriteLine($"Удаление книги «1984»: {library.RemoveBook("1984")}");
Console.WriteLine($"Всего книг после удаления: {library.BooksCount}");
