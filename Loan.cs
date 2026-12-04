public class Loan {
    public int Id { get; private set; }
    public string ReaderName { get; private set; }
    public Book? TargetBook { get; private set; }
    public bool IsFinished { get; private set; }

    public Loan(int id, string readerName) {
        Id = id;
        ReaderName = string.IsNullOrWhiteSpace(readerName) ? "Неизвестный читатель" : readerName.Trim();
        TargetBook = null;
        IsFinished = false;
    }

    public bool TryStart(Book book) {
        if (IsFinished) {
            return false;
        }
        if (TargetBook != null) {
            return false;
        }
        if (!book.IsAvailable) {
            return false;
        }

        TargetBook = book;
        return true;
    }

    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }
        if (TargetBook == null) {
            return false;
        }
        if (!TargetBook.IsAvailable) {
            return false;
        }

        TargetBook.BorrowBook();
        IsFinished = true;
        return true;
    }
}
