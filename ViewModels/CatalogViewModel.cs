using System.Collections.ObjectModel;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class CatalogViewModel : BaseViewModel
{
    private readonly BookService _books;
    private readonly ReadingListService _lists;
    private readonly ComplaintService _complaints;
    private readonly AdminService _admin;
    private readonly MainViewModel _main;
    private string _search = string.Empty;
    private string _sort = "title";

    public CatalogViewModel(BookService books, ReadingListService lists,
        ComplaintService complaints, AdminService admin, MainViewModel main)
    {
        _books = books; _lists = lists; _complaints = complaints; _admin = admin; _main = main;
        Books = [];
        Genres = [];
        SelectedGenreIds = [];
        LoadCommand      = new AsyncRelayCommand(LoadAsync);
        OpenBookCommand  = new RelayCommand<Book>(OpenBook);
        AddToListCommand = new AsyncRelayCommand<(CatalogBookItem, ReadingListType)>(AddToListAsync);
        _ = LoadAsync();
    }

    public ObservableCollection<CatalogBookItem> Books { get; }
    public ObservableCollection<Genre> Genres { get; }
    public ObservableCollection<int> SelectedGenreIds { get; }

    public string Search { get => _search; set { Set(ref _search, value); _ = LoadAsync(); } }
    public string Sort   { get => _sort;   set { Set(ref _sort,   value); _ = LoadAsync(); } }

    public AsyncRelayCommand LoadCommand { get; }
    public RelayCommand<Book> OpenBookCommand { get; }
    public AsyncRelayCommand<(CatalogBookItem, ReadingListType)> AddToListCommand { get; }

    private async Task LoadAsync()
    {
        var bookList = await _books.GetCatalogAsync(Search, Sort, [.. SelectedGenreIds]);

        // Загружаем текущие статусы книг пользователя одним запросом
        var statuses = _main.CurrentUser != null
            ? await _lists.GetBookStatusesAsync(_main.CurrentUser.Id)
            : new Dictionary<int, ReadingListType>();

        Books.Clear();
        foreach (var b in bookList)
        {
            statuses.TryGetValue(b.Id, out var st);
            Books.Add(new CatalogBookItem(b, statuses.ContainsKey(b.Id) ? st : null));
        }

        if (Genres.Count == 0)
        {
            var genres = await _books.GetGenresAsync();
            foreach (var g in genres) Genres.Add(g);
        }
    }

    private void OpenBook(Book? book)
    {
        if (book == null) return;
        _main.CurrentPage = new BookDetailViewModel(book.Id, _books, _lists, _complaints, _admin, _main);
        _main.Navigate(AppPage.BookDetail);
    }

    private async Task AddToListAsync((CatalogBookItem Item, ReadingListType Type) arg)
    {
        if (_main.CurrentUser == null) return;
        await _lists.AddOrMoveAsync(_main.CurrentUser.Id, arg.Item.Book.Id, arg.Type);
        arg.Item.ListIndex = (int)arg.Type + 1;
    }

    public void ToggleGenre(int genreId)
    {
        if (SelectedGenreIds.Contains(genreId)) SelectedGenreIds.Remove(genreId);
        else SelectedGenreIds.Add(genreId);
        _ = LoadAsync();
    }
}
