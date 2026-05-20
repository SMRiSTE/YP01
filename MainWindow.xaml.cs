using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;
    private readonly BookService _books;
    private readonly ReadingListService _lists;
    private readonly ComplaintService _complaints;
    private readonly AdminService _admin;

    public MainWindow(MainViewModel vm, AuthService auth, BookService books,
        ReadingListService lists, ComplaintService complaints, AdminService admin)
    {
        _vm = vm; _books = books; _lists = lists; _complaints = complaints; _admin = admin;
        InitializeComponent();
        DataContext = vm;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(MainViewModel.Page)) return;
            UpdateSidebarButtons();
            // После входа — автоматически открываем каталог
            if (vm.Page == AppPage.Catalog &&
                vm.CurrentPage is LoginViewModel or RegisterViewModel)
            {
                vm.CurrentPage = new CatalogViewModel(_books, _lists, _complaints, _admin, _vm);
            }
        };
    }

    private void UpdateSidebarButtons()
    {
        var page = _vm.Page;
        void SetStyle(System.Windows.Controls.Button btn, bool active)
        {
            var key = active ? "SidebarButtonActiveStyle" : "SidebarButtonStyle";
            if (FindResource(key) is System.Windows.Style style)
                btn.Style = style;
        }
        SetStyle(CatalogBtn, page is AppPage.Catalog or AppPage.BookDetail or AppPage.ReadBook);
        SetStyle(ListsBtn, page == AppPage.ReadingList);
        SetStyle(AuthorBtn, page == AppPage.Author);
        SetStyle(AdminBtn, page == AppPage.Admin);
    }

    private void CatalogBtn_Click(object sender, RoutedEventArgs e)
    {
        _vm.CurrentPage = new CatalogViewModel(_books, _lists, _complaints, _admin, _vm);
        _vm.Navigate(AppPage.Catalog);
    }

    private void ListsBtn_Click(object sender, RoutedEventArgs e)
    {
        _vm.CurrentPage = new ReadingListViewModel(_lists, _books, _complaints, _admin, _vm);
        _vm.Navigate(AppPage.ReadingList);
    }

    private void AuthorBtn_Click(object sender, RoutedEventArgs e)
    {
        _vm.CurrentPage = new AuthorViewModel(_books, _complaints, _vm);
        _vm.Navigate(AppPage.Author);
    }

    private void AdminBtn_Click(object sender, RoutedEventArgs e)
    {
        _vm.CurrentPage = new AdminViewModel(_admin);
        _vm.Navigate(AppPage.Admin);
    }

    private void ProfileBtn_Click(object sender, RoutedEventArgs e)
    {
        _vm.CurrentPage = new ProfileViewModel(App.Db!, _complaints, _vm);
        _vm.Navigate(AppPage.Profile);
    }

    private void LogoutBtn_Click(object sender, RoutedEventArgs e) => _vm.OnLoggedOut();
}
