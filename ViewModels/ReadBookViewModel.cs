using ReadWriteApp.Models;

namespace ReadWriteApp.ViewModels;

public class ReadBookViewModel : BaseViewModel
{
    private readonly MainViewModel _main;
    private readonly BookDetailViewModel _back;

    public ReadBookViewModel(Book book, MainViewModel main, BookDetailViewModel back)
    {
        Book = book; _main = main; _back = back;
        GoBackCommand = new RelayCommand(() => { _main.CurrentPage = _back; _main.Navigate(AppPage.BookDetail); });
    }

    public Book Book { get; }
    public RelayCommand GoBackCommand { get; }
}
