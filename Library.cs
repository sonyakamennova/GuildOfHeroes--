public class Library {
    private List<Book> _books = new List<Book>();

    public string Name { get; private set; }

    public int BooksCount {
        get { return _books.Count; }
    }

    public Library(string name) {
        Name = name;
    }

    public bool AddBook(Book book) {
        if (FindBookByTitle(book.Title) != null) {
            return false;
        }

        _books.Add(book);
        return true;
    }

    public Book? FindBookByTitle(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            return null;
        }

        string searchTitle = title.Trim();

        foreach (Book book in _books) {
            if (string.Equals(book.Title, searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return book;
            }
        }

        return null;
    }

    public bool RemoveBook(string title) {
        Book? book = FindBookByTitle(title);
        if (book == null) {
            return false;
        }

        return _books.Remove(book);
    }

    public List<Book> GetBooks() {
        List<Book> result = new List<Book>();
        foreach (Book book in _books) {
            result.Add(book);
        }
        return result;
    }

    public int CountAvailableBooks() {
        int count = 0;
        foreach (Book book in _books) {
            if (book.IsAvailable) {
                count++;
            }
        }
        return count;
    }     private List<Loan> _loans = new List<Loan>();

    public bool IsBookBusy(Book book) {
        foreach (Loan loan in _loans) {
            if (loan.Status == LoanStatus.Active && loan.TargetBook == book) {
                return true;
            }
        }
        return false;
    }

    public bool TryIssueBook(Loan loan, string bookTitle) {
        Book? book = FindBookByTitle(bookTitle);
        if (book == null) {
            return false;
        }
        if (IsBookBusy(book)) {
            return false;
        }

        if (loan.TryStart(book)) {
            _loans.Add(loan);
            return true;
        }
        return false;
    }

    
}

