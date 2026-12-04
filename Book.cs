public class Book {
    public string Title;
    public string Author;
    public int Year;
    public int Pages;
    public bool IsAvailable;

    public Book(string title, string author, int year, int pages) {
        Title = title;
        Author = author;
        Year = year;
        Pages = pages;
        IsAvailable = true;
    }

    // Метод 1: добавление страниц (с параметром и защитой return)
    public void AddPages(int extraPages) {
        if (extraPages <= 0) {
            return;
        }

        Pages += extraPages;
    }

    // Метод 2: выдача книги читателю (изменяет состояние)
    public void BorrowBook() {
        if (!IsAvailable) {
            return;
        }

        IsAvailable = false;
    }

    // Метод 3: возврат строки с описанием книги (возвращаемое значение)
    public string GetBookInfo() {
        string status = IsAvailable ? "Доступна" : "Выдана";
        return $"«{Title}» ({Author}, {Year} г.), стр.: {Pages} — [{status}]";
    }
}
