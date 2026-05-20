using System.Collections.ObjectModel;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class ReadingListViewModel : BaseViewModel
{
    private readonly ReadingListService _lists;
    private readonly BookService _books;
    private readonly ComplaintService _complaints;
    private readonly AdminService _admin;
    private readonly MainViewModel _main;
    private ReadingListType _activeTab = ReadingListType.Abandoned;
    private string _search = string.Empty;
    private string _sort = "title";

    public ReadingListViewModel(ReadingListService lists, BookService books,
        ComplaintService complaints, AdminService admin, MainViewModel main)
    {
        _lists = lists; _books = books; _complaints = complaints; _admin = admin; _main = main;
        Books = [];
        Genres = [];
        SelectedGenreIds = [];
        RemoveCommand = new AsyncRelayCommand<Book>(RemoveAsync);
        MoveCommand = new AsyncRelayCommand<(Book, ReadingListType)>(MoveAsync);
        OpenBookCommand = new RelayCommand<Book>(OpenBook);
        _ = LoadAsync();
        _ = LoadGenresAsync();
    }

    public ObservableCollection<Book> Books { get; }
    public ObservableCollection<Genre> Genres { get; }
    public ObservableCollection<int> SelectedGenreIds { get; }

    public ReadingListType ActiveTab { get => _activeTab; set { Set(ref _activeTab, value); _ = LoadAsync(); } }
    public string Search { get => _search; set { Set(ref _search, value); _ = LoadAsync(); } }
    public string Sort { get => _sort; set { Set(ref _sort, value); _ = LoadAsync(); } }

    public AsyncRelayCommand<Book> RemoveCommand { get; }
    public AsyncRelayCommand<(Book, ReadingListType)> MoveCommand { get; }
    public RelayCommand<Book> OpenBookCommand { get; }

    private async Task LoadAsync()
    {
        if (_main.CurrentUser == null) return;
        var books = await _lists.GetListAsync(_main.CurrentUser.Id, ActiveTab, Search, Sort, [.. SelectedGenreIds]);
        Books.Clear();
        foreach (var b in books) Books.Add(b);
    }

    private async Task LoadGenresAsync()
    {
        if (Genres.Count > 0) return;
        var genres = await _books.GetGenresAsync();
        foreach (var g in genres) Genres.Add(g);
    }

    private async Task RemoveAsync(Book? book)
    {
        if (book == null || _main.CurrentUser == null) return;
        await _lists.RemoveAsync(_main.CurrentUser.Id, book.Id);
        await LoadAsync();
    }

    private async Task MoveAsync((Book Book, ReadingListType Type) arg)
    {
        if (_main.CurrentUser == null) return;
        await _lists.AddOrMoveAsync(_main.CurrentUser.Id, arg.Book.Id, arg.Type);
        await LoadAsync();
    }

    private void OpenBook(Book? book)
    {
        if (book == null) return;
        _main.CurrentPage = new BookDetailViewModel(book.Id, _books, _lists, _complaints, _admin, _main);
        _main.Navigate(AppPage.BookDetail);
    }

    public void ToggleGenre(int genreId)
    {
        if (SelectedGenreIds.Contains(genreId)) SelectedGenreIds.Remove(genreId);
        else SelectedGenreIds.Add(genreId);
        _ = LoadAsync();
    }
}
