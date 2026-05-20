using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class BookDetailView : UserControl
{
    public BookDetailView() => InitializeComponent();

    private void AddToList_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm || sender is not ComboBox cb || cb.SelectedIndex <= 0) return;
        vm.AddToListCommand.Execute((ReadingListType)(cb.SelectedIndex - 1)); // 0 = плейсхолдер
    }

    private void Rating_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is BookDetailViewModel vm && sender is ComboBox cb)
            vm.ReviewRating = cb.SelectedIndex + 1;
    }

    private async void ReportBook_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm) return;
        var dlg = new InputDialog("Жалоба на книгу", "Причина жалобы:");
        if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
            await vm.ReportBookAsync(dlg.Result);
    }

    private async void ReportAuthor_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm) return;
        var dlg = new InputDialog("Жалоба на автора", "Причина жалобы:");
        if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
            await vm.ReportAuthorAsync(dlg.Result);
    }

    private async void FreezeBook_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm) return;
        var dlg = new InputDialog("Заморозить книгу", "Причина заморозки:");
        if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
            await vm.FreezeBookAsync(dlg.Result);
    }

    private async void ReportReview_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm) return;
        if (sender is not Button btn || btn.Tag is not Review review) return;
        var dlg = new InputDialog("Жалоба на отзыв", "Причина жалобы:");
        if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
            await vm.ReportReviewAsync(review.Id, dlg.Result);
    }

    private async void FreezeReview_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not BookDetailViewModel vm) return;
        if (sender is not Button btn || btn.Tag is not Review review) return;
        var dlg = new InputDialog("Заморозить отзыв", "Причина заморозки:");
        if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
            await vm.FreezeReviewAsync(review.Id, dlg.Result);
    }
}
