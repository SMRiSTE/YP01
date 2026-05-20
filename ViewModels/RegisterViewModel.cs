using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _auth;
    private readonly MainViewModel _main;
    private string _userName = string.Empty, _displayName = string.Empty,
        _email = string.Empty, _password = string.Empty, _confirmPassword = string.Empty, _error = string.Empty;

    public RegisterViewModel(AuthService auth, MainViewModel main)
    {
        _auth = auth; _main = main;
        RegisterCommand = new AsyncRelayCommand(RegisterAsync);
        GoToLoginCommand = new RelayCommand(() => _main.CurrentPage = new LoginViewModel(_auth, _main));
    }

    public string UserName { get => _userName; set => Set(ref _userName, value); }
    public string DisplayName { get => _displayName; set => Set(ref _displayName, value); }
    public string Email { get => _email; set => Set(ref _email, value); }
    public string Password { get => _password; set => Set(ref _password, value); }
    public string ConfirmPassword { get => _confirmPassword; set => Set(ref _confirmPassword, value); }
    public string Error { get => _error; set => Set(ref _error, value); }

    public AsyncRelayCommand RegisterCommand { get; }
    public RelayCommand GoToLoginCommand { get; }

    private async Task RegisterAsync()
    {
        Error = string.Empty;
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(DisplayName) ||
            string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        { Error = "Заполните все поля"; return; }
        if (Password != ConfirmPassword) { Error = "Пароли не совпадают"; return; }
        if (Password.Length < 6) { Error = "Пароль: минимум 6 символов"; return; }

        var (ok, err) = await _auth.RegisterAsync(UserName, DisplayName, Email, Password);
        if (ok) _main.OnLoggedIn();
        else Error = err;
    }
}
