public class Loan {
    public int Id { get; private set; }
    public string ReaderName { get; private set; }
    public Book? TargetBook { get; private set; }
    public LoanStatus Status { get; private set; }

    public Loan(int id, string readerName) {
        Id = id;
        ReaderName = string.IsNullOrWhiteSpace(readerName) ? "Неизвестный читатель" : readerName.Trim();
        TargetBook = null;
        Status = LoanStatus.Open;
    }

    public bool TryStart(Book book) {
        if (Status != LoanStatus.Open) {
            return false;
        }
        if (!book.IsAvailable) {
            return false;
        }

        TargetBook = book;
        book.BorrowBook();
        Status = LoanStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != LoanStatus.Active) {
            return false;
        }
        if (TargetBook == null) {
            return false;
        }

        TargetBook.ReturnBook();
        Status = LoanStatus.Returned;
        return true;
    }

    public bool TryCancel() {
        if (Status != LoanStatus.Open && Status != LoanStatus.Active) {
            return false;
        }

        if (Status == LoanStatus.Active && TargetBook != null) {
            TargetBook.ReturnBook();
        }

        Status = LoanStatus.Cancelled;
        return true;
    }
}
