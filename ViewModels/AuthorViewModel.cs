using System.Collections.ObjectModel;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class AuthorViewModel : BaseViewModel
{
    private readonly BookService _books;
    private readonly ComplaintService _complaints;
    private readonly MainViewModel _main;
    private bool _isEditing;
    private Book? _editingBook;
    private string _title = string.Empty, _description = string.Empty, _content = string.Empty;
    private string? _coverPath;
    private string _formError = string.Empty;

    public AuthorViewModel(BookService books, ComplaintService complaints, MainViewModel main)
    {
        _books = books; _complaints = complaints; _main = main;
        PublishedBooks = [];
        FrozenBooks = [];
        AllGenres = [];
        SelectedGenreIds = [];
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        EditCommand = new RelayCommand<Book>(StartEdit);
        CancelEditCommand = new RelayCommand(CancelEdit);
        NewBookCommand = new RelayCommand(StartNew);
        DisputeCommand = new AsyncRelayCommand<(int BookId, string Reason)>(DisputeAsync);
        _ = LoadAsync();
    }

    // Два отдельных списка по заданию
    public ObservableCollection<Book> PublishedBooks { get; }
    public ObservableCollection<Book> FrozenBooks { get; }
    public bool HasPublishedBooks => PublishedBooks.Count > 0;
    public bool HasFrozenBooks => FrozenBooks.Count > 0;

    public ObservableCollection<Genre> AllGenres { get; }
    public ObservableCollection<int> SelectedGenreIds { get; }
    public bool IsEditing { get => _isEditing; set => Set(ref _isEditing, value); }
    public string Title { get => _title; set => Set(ref _title, value); }
    public string Description { get => _description; set => Set(ref _description, value); }
    public string Content { get => _content; set => Set(ref _content, value); }
    public string? CoverPath { get => _coverPath; set => Set(ref _coverPath, value); }
    public string FormError { get => _formError; set => Set(ref _formError, value); }
    public string FormTitle => _editingBook == null ? "Новая книга" : "Редактировать книгу";

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand SaveCommand { get; }
    public RelayCommand<Book> EditCommand { get; }
    public RelayCommand CancelEditCommand { get; }
    public RelayCommand NewBookCommand { get; }
    public AsyncRelayCommand<(int BookId, string Reason)> DisputeCommand { get; }

    private async Task LoadAsync()
    {
        if (_main.CurrentUser == null) return;
        var all = await _books.GetAuthorBooksAsync(_main.CurrentUser.Id);

        PublishedBooks.Clear();
        FrozenBooks.Clear();
        foreach (var b in all)
        {
            if (b.IsFrozen) FrozenBooks.Add(b);
            else PublishedBooks.Add(b);
        }
        OnPropertyChanged(nameof(HasPublishedBooks));
        OnPropertyChanged(nameof(HasFrozenBooks));

        if (AllGenres.Count == 0)
        {
            var genres = await _books.GetGenresAsync();
            foreach (var g in genres) AllGenres.Add(g);
        }
    }

    private void StartNew()
    {
        _editingBook = null;
        Title = Description = Content = string.Empty;
        CoverPath = null;
        SelectedGenreIds.Clear();
        FormError = string.Empty;
        IsEditing = true;
    }

    private void StartEdit(Book? book)
    {
        if (book == null) return;
        _editingBook = book;
        Title = book.Title;
        Description = book.Description;
        Content = book.Content;
        CoverPath = book.CoverImagePath;
        SelectedGenreIds.Clear();
        foreach (var bg in book.BookGenres) SelectedGenreIds.Add(bg.GenreId);
        FormError = string.Empty;
        IsEditing = true;
    }

    private void CancelEdit() => IsEditing = false;

    private async Task SaveAsync()
    {
        FormError = string.Empty;
        if (string.IsNullOrWhiteSpace(Title)) { FormError = "Введите название"; return; }
        if (string.IsNullOrWhiteSpace(Content)) { FormError = "Введите текст книги"; return; }

        if (_editingBook == null)
            await _books.CreateBookAsync(Title, Description, Content, _main.CurrentUser!.Id, [.. SelectedGenreIds], CoverPath);
        else
            await _books.UpdateBookAsync(_editingBook, Title, Description, Content, [.. SelectedGenreIds], CoverPath);

        IsEditing = false;
        await LoadAsync();
    }

    private async Task DisputeAsync((int BookId, string Reason) arg)
    {
        if (_main.CurrentUser == null || string.IsNullOrWhiteSpace(arg.Reason)) return;
        await _complaints.DisputeBookFreezeAsync(arg.BookId, _main.CurrentUser.Id, arg.Reason);
    }

    public void ToggleGenre(int genreId)
    {
        if (SelectedGenreIds.Contains(genreId)) SelectedGenreIds.Remove(genreId);
        else SelectedGenreIds.Add(genreId);
    }
}
