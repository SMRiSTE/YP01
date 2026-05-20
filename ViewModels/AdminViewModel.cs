using System.Collections.ObjectModel;
using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public enum AdminTab { Complaints, Disputes, Applications, FrozenItems, Users }

public class AdminViewModel : BaseViewModel
{
    private readonly AdminService _admin;
    private AdminTab _activeTab = AdminTab.Complaints;

    public AdminViewModel(AdminService admin)
    {
        _admin = admin;
        Complaints = [];
        Disputes = [];
        Applications = [];
        FrozenBooks = [];
        FrozenReviews = [];
        FrozenUsers = [];
        Users = [];

        ResolveComplaintCommand = new AsyncRelayCommand<(int Id, bool Accept)>(
            async arg => { await _admin.ResolveComplaintAsync(arg.Id, arg.Accept); await LoadAsync(); });
        ResolveDisputeCommand = new AsyncRelayCommand<(int Id, bool Accept)>(
            async arg => { await _admin.ResolveDisputeAsync(arg.Id, arg.Accept); await LoadAsync(); });
        ResolveApplicationCommand = new AsyncRelayCommand<(int Id, bool Accept)>(
            async arg => { await _admin.ResolveApplicationAsync(arg.Id, arg.Accept); await LoadAsync(); });
        ChangeRoleCommand = new AsyncRelayCommand<(int UserId, UserRole Role)>(
            async arg => { await _admin.ChangeRoleAsync(arg.UserId, arg.Role); await LoadUsersAsync(); });
        ChangePasswordCommand = new AsyncRelayCommand<(int UserId, string Pwd)>(
            async arg => { await _admin.ChangePasswordAsync(arg.UserId, BCrypt.Net.BCrypt.HashPassword(arg.Pwd)); await LoadUsersAsync(); });
        FreezeUserCommand = new AsyncRelayCommand<(int UserId, string Reason)>(
            async arg => { await _admin.FreezeUserAsync(arg.UserId, arg.Reason); await LoadUsersAsync(); });
        UnfreezeBookCommand = new AsyncRelayCommand<int>(
            async id => { await _admin.UnfreezeBookAsync(id); await LoadFrozenAsync(); });
        UnfreezeReviewCommand = new AsyncRelayCommand<int>(
            async id => { await _admin.UnfreezeReviewAsync(id); await LoadFrozenAsync(); });
        UnfreezeUserCommand = new AsyncRelayCommand<int>(
            async id => { await _admin.UnfreezeUserAsync(id); await LoadFrozenAsync(); });

        _ = LoadAsync();
    }

    public AdminTab ActiveTab { get => _activeTab; set { Set(ref _activeTab, value); _ = LoadAsync(); } }

    public ObservableCollection<Complaint> Complaints { get; }
    public ObservableCollection<FreezeDispute> Disputes { get; }
    public ObservableCollection<AuthorApplication> Applications { get; }
    public ObservableCollection<Book> FrozenBooks { get; }
    public ObservableCollection<Review> FrozenReviews { get; }
    public ObservableCollection<User> FrozenUsers { get; }
    public ObservableCollection<User> Users { get; }

    public AsyncRelayCommand<(int Id, bool Accept)> ResolveComplaintCommand { get; }
    public AsyncRelayCommand<(int Id, bool Accept)> ResolveDisputeCommand { get; }
    public AsyncRelayCommand<(int Id, bool Accept)> ResolveApplicationCommand { get; }
    public AsyncRelayCommand<(int UserId, UserRole Role)> ChangeRoleCommand { get; }
    public AsyncRelayCommand<(int UserId, string Pwd)> ChangePasswordCommand { get; }
    public AsyncRelayCommand<(int UserId, string Reason)> FreezeUserCommand { get; }
    public AsyncRelayCommand<int> UnfreezeBookCommand { get; }
    public AsyncRelayCommand<int> UnfreezeReviewCommand { get; }
    public AsyncRelayCommand<int> UnfreezeUserCommand { get; }

    private async Task LoadAsync()
    {
        switch (ActiveTab)
        {
            case AdminTab.Complaints:
                var complaints = await _admin.GetPendingComplaintsAsync();
                Complaints.Clear(); foreach (var c in complaints) Complaints.Add(c); break;
            case AdminTab.Disputes:
                var disputes = await _admin.GetPendingDisputesAsync();
                Disputes.Clear(); foreach (var d in disputes) Disputes.Add(d); break;
            case AdminTab.Applications:
                var apps = await _admin.GetPendingApplicationsAsync();
                Applications.Clear(); foreach (var a in apps) Applications.Add(a); break;
            case AdminTab.FrozenItems:
                await LoadFrozenAsync(); break;
            case AdminTab.Users:
                await LoadUsersAsync(); break;
        }
    }

    private async Task LoadFrozenAsync()
    {
        var books = await _admin.GetFrozenBooksAsync();
        FrozenBooks.Clear(); foreach (var b in books) FrozenBooks.Add(b);

        var reviews = await _admin.GetFrozenReviewsAsync();
        FrozenReviews.Clear(); foreach (var r in reviews) FrozenReviews.Add(r);

        var users = await _admin.GetFrozenUsersAsync();
        FrozenUsers.Clear(); foreach (var u in users) FrozenUsers.Add(u);
    }

    private async Task LoadUsersAsync()
    {
        var users = await _admin.GetAllUsersAsync();
        Users.Clear(); foreach (var u in users) Users.Add(u);
    }
}
