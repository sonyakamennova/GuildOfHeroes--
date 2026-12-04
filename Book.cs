public class Book {
    private string _title = "Без названия";

    public string Title {
        get {
            return _title;
        }

        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _title = "Без названия";
                return;
            }

            _title = value.Trim();
        }
    }

    public string Author { get; private set; }
    public int Year { get; private set; }
    public int Pages { get; private set; }
    public bool IsAvailable { get; private set; }

    public Book(string title, string author, int year, int pages) {
        Title = title;
        Author = string.IsNullOrWhiteSpace(author) ? "Неизвестный автор" : author.Trim();
        Year = year > 0 ? year : 2000;
        Pages = pages > 0 ? pages : 1;
        IsAvailable = true;
    }

    public void AddPages(int extraPages) {
        if (extraPages <= 0) {
            return;
        }

        Pages += extraPages;
    }

    public void BorrowBook() {
        if (!IsAvailable) {
            return;
        }

        IsAvailable = false;
    }

    public void ReturnBook() {
        if (IsAvailable) {
            return;
        }

        IsAvailable = true;
    }

    public string GetBookInfo() {
        string status = IsAvailable ? "Доступна" : "Выдана";
        return $"«{Title}» ({Author}, {Year} г.), стр.: {Pages} — [{status}]";
    }
}
