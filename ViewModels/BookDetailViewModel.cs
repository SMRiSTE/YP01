using System.Collections.ObjectModel;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class BookDetailViewModel : BaseViewModel
{
    private readonly BookService _books;
    private readonly ReadingListService _lists;
    private readonly ComplaintService _complaints;
    private readonly AdminService _admin;
    private readonly MainViewModel _main;
    private readonly int _bookId;
    private Book? _book;
    private string _reviewText = string.Empty;
    private int _reviewRating = 5;
    private bool _userHasReviewed;
    private ReadingListType? _currentListType;

    public BookDetailViewModel(int bookId, BookService books, ReadingListService lists,
        ComplaintService complaints, AdminService admin, MainViewModel main)
    {
        _bookId = bookId; _books = books; _lists = lists;
        _complaints = complaints; _admin = admin; _main = main;
        Reviews = [];
        LoadCommand = new AsyncRelayCommand(LoadAsync);
        AddReviewCommand = new AsyncRelayCommand(AddReviewAsync);
        AddToListCommand = new AsyncRelayCommand<ReadingListType>(AddToListAsync);
        ReadCommand = new RelayCommand(OpenRead);
        GoBackCommand = new RelayCommand(() =>
        {
            _main.CurrentPage = new CatalogViewModel(_books, _lists, _complaints, _admin, _main);
            _main.Navigate(AppPage.Catalog);
        });
        _ = LoadAsync();
    }

    public Book? Book { get => _book; set => Set(ref _book, value); }
    public ObservableCollection<Review> Reviews { get; }
    public string ReviewText { get => _reviewText; set => Set(ref _reviewText, value); }
    public int ReviewRating { get => _reviewRating; set => Set(ref _reviewRating, value); }
    public bool UserHasReviewed { get => _userHasReviewed; set => Set(ref _userHasReviewed, value); }
    public ReadingListType? CurrentListType { get => _currentListType; set => Set(ref _currentListType, value); }
    public bool IsAdmin => _main.IsAdmin;

    public AsyncRelayCommand LoadCommand { get; }
    public AsyncRelayCommand AddReviewCommand { get; }
    public AsyncRelayCommand<ReadingListType> AddToListCommand { get; }
    public RelayCommand ReadCommand { get; }
    public RelayCommand GoBackCommand { get; }

    public async Task ReportBookAsync(string reason)
    {
        if (_main.CurrentUser == null || Book == null) return;
        await _complaints.ReportBookAsync(Book.Id, _main.CurrentUser.Id, reason);
    }

    public async Task ReportAuthorAsync(string reason)
    {
        if (_main.CurrentUser == null || Book == null) return;
        await _complaints.ReportAuthorAsync(Book.AuthorId, _main.CurrentUser.Id, reason);
    }

    public async Task ReportReviewAsync(int reviewId, string reason)
    {
        if (_main.CurrentUser == null) return;
        await _complaints.ReportReviewAsync(reviewId, _main.CurrentUser.Id, reason);
    }

    public async Task FreezeBookAsync(string reason)
    {
        if (Book == null) return;
        await _admin.FreezeBookAsync(Book.Id, reason);
        await LoadAsync();
    }

    public async Task FreezeReviewAsync(int reviewId, string reason)
    {
        await _admin.FreezeReviewAsync(reviewId, reason);
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Book = await _books.GetBookAsync(_bookId);
        if (Book == null) return;
        Reviews.Clear();
        foreach (var r in Book.Reviews.Where(r => !r.IsFrozen).OrderByDescending(r => r.CreatedAt))
            Reviews.Add(r);
        if (_main.CurrentUser != null)
        {
            UserHasReviewed = await _books.UserHasReviewedAsync(_bookId, _main.CurrentUser.Id);
            CurrentListType = await _lists.GetBookListTypeAsync(_main.CurrentUser.Id, _bookId);
        }
    }

    private async Task AddReviewAsync()
    {
        if (_main.CurrentUser == null || string.IsNullOrWhiteSpace(ReviewText)) return;
        await _books.AddReviewAsync(_bookId, _main.CurrentUser.Id, ReviewText, ReviewRating);
        ReviewText = string.Empty;
        await LoadAsync();
    }

    private async Task AddToListAsync(ReadingListType type)
    {
        if (_main.CurrentUser == null) return;
        await _lists.AddOrMoveAsync(_main.CurrentUser.Id, _bookId, type);
        CurrentListType = type;
    }

    private void OpenRead()
    {
        if (Book == null) return;
        _main.CurrentPage = new ReadBookViewModel(Book, _main, this);
        _main.Navigate(AppPage.ReadBook);
    }
}
