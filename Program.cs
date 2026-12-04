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

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());

// === ЛИЧНЫЙ ПРОЕКТ: БИБЛИОТЕКА (ЭТАП 12) ===
Console.WriteLine("\n=== БИБЛИОТЕКА: ОФОРМЛЕНИЕ ВЫДАЧИ ===");
Library library = new Library("Городская библиотека");
Book book1 = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("1984", "Джордж Оруэлл", 1949, 328);
book2.BorrowBook(); // Книга 2 уже выдана

library.AddBook(book1);
library.AddBook(book2);

Loan loan1 = new Loan(501, "Иван Петров");
Console.WriteLine($"Попытка оформить уже выданную книгу «1984»: {loan1.TryStart(book2)}");
Console.WriteLine($"Старт оформления «Мастер и Маргарита»: {loan1.TryStart(book1)}");
Console.WriteLine($"Завершение выдачи (книга списывается): {loan1.TryFinish()}");
Console.WriteLine($"Повторное завершение той же выдачи: {loan1.TryFinish()}");

Book? checkBook = library.FindBookByTitle("Мастер и Маргарита");
if (checkBook != null) {
    Console.WriteLine($"Проверка книги в каталоге: {checkBook.GetBookInfo()}");
}
