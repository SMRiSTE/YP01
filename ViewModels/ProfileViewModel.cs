using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Data;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly AppDbContext _db;
    private readonly ComplaintService _complaints;
    private readonly MainViewModel _main;
    private User? _user;
    private string _applyMessage = string.Empty;
    private string _disputeReason = string.Empty;

    public ProfileViewModel(AppDbContext db, ComplaintService complaints, MainViewModel main)
    {
        _db = db; _complaints = complaints; _main = main;
        Reviews = [];
        ApplyForAuthorCommand = new AsyncRelayCommand(ApplyAsync);
        DisputeFreezeCommand = new AsyncRelayCommand(DisputeAsync);
        _ = LoadAsync();
    }

    public User? User
    {
        get => _user;
        set { Set(ref _user, value); OnPropertyChanged(nameof(CanApply)); OnPropertyChanged(nameof(HasPendingApp)); }
    }
    public ObservableCollection<Review> Reviews { get; }

    public string ApplyMessage { get => _applyMessage; set => Set(ref _applyMessage, value); }
    public string DisputeReason { get => _disputeReason; set => Set(ref _disputeReason, value); }

    public bool CanApply => User?.Role == UserRole.Reader && User.AuthorApplication?.Status != ApplicationStatus.Pending;
    public bool HasPendingApp => User?.AuthorApplication?.Status == ApplicationStatus.Pending;

    public AsyncRelayCommand ApplyForAuthorCommand { get; }
    public AsyncRelayCommand DisputeFreezeCommand { get; }

    private async Task LoadAsync()
    {
        if (_main.CurrentUser == null) return;
        User = await _db.Users
            .Include(u => u.Reviews).ThenInclude(r => r.Book)
            .Include(u => u.AuthorApplication)
            .FirstOrDefaultAsync(u => u.Id == _main.CurrentUser.Id);

        Reviews.Clear();
        if (User != null)
            foreach (var r in User.Reviews.OrderByDescending(r => r.CreatedAt))
                Reviews.Add(r);
    }

    private async Task ApplyAsync()
    {
        if (_main.CurrentUser == null || string.IsNullOrWhiteSpace(ApplyMessage)) return;
        await _complaints.ApplyForAuthorAsync(_main.CurrentUser.Id, ApplyMessage);
        ApplyMessage = string.Empty;
        await LoadAsync();
    }

    private async Task DisputeAsync()
    {
        if (_main.CurrentUser == null || string.IsNullOrWhiteSpace(DisputeReason)) return;
        await _complaints.DisputeAccountFreezeAsync(_main.CurrentUser.Id, DisputeReason);
        DisputeReason = string.Empty;
    }
}
