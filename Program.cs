// === ОСНОВНОЙ ПРОЕКТ: ГИЛЬДИЯ ГЕРОЕВ ===
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);

alexander.TakeDamage(10);
alexander.Heal(10);

Console.WriteLine(">>> Участники готовы <<<");
Console.WriteLine();
Console.WriteLine(yaroslav.GetInfo());
Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());
Console.WriteLine();
Console.WriteLine(alexander.GetInfo());
Console.WriteLine($"Предел здоровья Александра: {alexander.MaxHealth}");

// === СОБСТВЕННЫЙ ПРОЕКТ: БИБЛИОТЕКА ===
Console.WriteLine("\n=== БИБЛИОТЕКА: ПРОВЕРКА ИНКАПСУЛЯЦИИ ===");
Book book1 = new Book("   Мастер и Маргарита   ", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("   ", "Джордж Оруэлл", 1949, -50);

Console.WriteLine($"До действий (Книга 1): {book1.GetBookInfo()}");
book1.AddPages(20);
book1.AddPages(-15);
book1.BorrowBook();

Console.WriteLine($"После действий (Книга 1): {book1.GetBookInfo()}");
Console.WriteLine($"Независимая Книга 2 (с проверкой конструктора): {book2.GetBookInfo()}");
