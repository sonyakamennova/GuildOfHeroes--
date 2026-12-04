Book book1 = new Book("Мастер и Маргарита", "Михаил Булгаков", 1967, 480);
Book book2 = new Book("1984", "Джордж Оруэлл", 1949, 328);
Book book3 = new Book("Ведьмак: Последнее желание", "Анджей Сапковский", 1993, 320);

book1.IsAvailable = false; // Проверяем, что объекты независимы (первую книгу взяли)

Console.WriteLine(">>> Книга 1 <<<");
Console.WriteLine($"Название: {book1.Title} | Автор: {book1.Author} | Год: {book1.Year} | Стр.: {book1.Pages} | Доступна: {book1.IsAvailable}");

Console.WriteLine(">>> Книга 2 <<<");
Console.WriteLine($"Название: {book2.Title} | Автор: {book2.Author} | Год: {book2.Year} | Стр.: {book2.Pages} | Доступна: {book2.IsAvailable}");

Console.WriteLine(">>> Книга 3 <<<");
Console.WriteLine($"Название: {book3.Title} | Автор: {book3.Author} | Год: {book3.Year} | Стр.: {book3.Pages} | Доступна: {book3.IsAvailable}");
