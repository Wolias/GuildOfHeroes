public class Book {
    private string _title = "Без названия";
    public string Title { get { return _title; } private set { _title = string.IsNullOrWhiteSpace(value) ? "Без названия" : value.Trim(); } }
    public int Pages { get; private set; }

    public Book(string title, int pages) {
        Title = title;
        Pages = pages < 1 ? 1 : pages; 
    }
    public void AddPages(int count) {
        if (count <= 0) return;
        Pages += count;
    }
}