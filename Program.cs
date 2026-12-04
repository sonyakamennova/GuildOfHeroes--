// === ОСНОВНОЙ ПРОЕКТ: ГИЛЬДИЯ ГЕРОЕВ ===
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(25);
anastasia.TakeDamage(30);

Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

bool yaroslavAlive = yaroslav.IsAlive();
Console.WriteLine($"Ярослав жив: {yaroslavAlive}");
Console.WriteLine($"Артём жив: {artem.IsAlive()}");

if (yaroslavAlive) {
    Console.WriteLine("Ярослав может продолжать приключение.");
} else {
    Console.WriteLine("Ярослав больше не может сражаться.");
}

string info = yaroslav.GetInfo();
Console.WriteLine("Строка получена. Сейчас выведем её:");
Console.WriteLine(info);

Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());
Console.WriteLine("\n=== СОБСТВЕННЫЙ ПРОЕКТ: БИБЛИОТЕКА ===");
Book book1 = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("1984", "Джордж Оруэлл", 1949, 328);

Console.WriteLine($"Страниц до вызова: {book1.Pages}");
book1.AddPages(20);
Console.WriteLine($"Страниц после AddPages(20): {book1.Pages}");
book1.AddPages(-15);
Console.WriteLine($"Страниц после недопустимого AddPages(-15): {book1.Pages}");

book1.BorrowBook();

Console.WriteLine("\n>>> Книга 1 <<<");
Console.WriteLine(book1.GetBookInfo());
Console.WriteLine("\n>>> Книга 2 <<<");
Console.WriteLine(book2.GetBookInfo());
