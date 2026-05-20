using ReadWriteApp.Services;

namespace ReadWriteApp.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _auth;
    private readonly MainViewModel _main;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _error = string.Empty;

    public LoginViewModel(AuthService auth, MainViewModel main)
    {
        _auth = auth;
        _main = main;
        LoginCommand = new AsyncRelayCommand(LoginAsync);
        GoToRegisterCommand = new RelayCommand(() => _main.CurrentPage = new RegisterViewModel(_auth, _main));
    }

    public string UserName { get => _userName; set => Set(ref _userName, value); }
    public string Password { get => _password; set => Set(ref _password, value); }
    public string Error { get => _error; set => Set(ref _error, value); }

    public AsyncRelayCommand LoginCommand { get; }
    public RelayCommand GoToRegisterCommand { get; }

    private async Task LoginAsync()
    {
        Error = string.Empty;
        if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
        { Error = "Заполните все поля"; return; }

        var ok = await _auth.LoginAsync(UserName, Password);
        if (ok) _main.OnLoggedIn();
        else Error = "Неверный логин или пароль";
    }
}
