using ReadWriteApp.Models;
using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public enum AppPage { Login, Register, Catalog, BookDetail, ReadBook, ReadingList, Profile, Author, Admin }

public class MainViewModel : BaseViewModel
{
    private readonly AuthService _auth;
    private BaseViewModel? _currentPage;
    private AppPage _page = AppPage.Login;

    public MainViewModel(AuthService auth)
    {
        _auth = auth;
        CurrentPage = new LoginViewModel(auth, this);
    }

    public BaseViewModel? CurrentPage
    {
        get => _currentPage;
        set => Set(ref _currentPage, value);
    }

    public AppPage Page
    {
        get => _page;
        set => Set(ref _page, value);
    }

    public User? CurrentUser => _auth.CurrentUser;
    public bool IsLoggedIn => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    public bool IsAuthor => CurrentUser?.Role is UserRole.Author or UserRole.Admin;
    public bool IsFrozen => CurrentUser?.IsFrozen == true;

    public async void Navigate(AppPage page)
    {
        // Перечитываем данные пользователя из БД перед каждым переходом,
        // чтобы изменения роли/заморозки отображались сразу без перезахода
        if (_auth.CurrentUser != null)
            await _auth.RefreshCurrentUserAsync();

        Page = page;
        NotifyUserProperties();
    }

    public void OnLoggedIn()
    {
        NotifyUserProperties();
        Navigate(AppPage.Catalog);
    }

    public void OnLoggedOut()
    {
        _auth.Logout();
        NotifyUserProperties();
        CurrentPage = new LoginViewModel(_auth, this);
        Page = AppPage.Login;
    }

    private void NotifyUserProperties()
    {
        OnPropertyChanged(nameof(CurrentUser));
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(IsAuthor));
        OnPropertyChanged(nameof(IsFrozen));
    }
}
