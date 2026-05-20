using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Models;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class AdminView : UserControl
{
    public AdminView() => InitializeComponent();

    private void Tab_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not AdminViewModel vm || sender is not TabControl tc) return;
        vm.ActiveTab = tc.SelectedIndex switch
        {
            0 => AdminTab.Complaints,
            1 => AdminTab.Disputes,
            2 => AdminTab.Applications,
            3 => AdminTab.FrozenItems,
            _ => AdminTab.Users
        };
    }

    private void AcceptComplaint_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Complaint c } && DataContext is AdminViewModel vm)
            vm.ResolveComplaintCommand.Execute((c.Id, true));
    }

    private void RejectComplaint_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Complaint c } && DataContext is AdminViewModel vm)
            vm.ResolveComplaintCommand.Execute((c.Id, false));
    }

    private void AcceptDispute_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: FreezeDispute d } && DataContext is AdminViewModel vm)
            vm.ResolveDisputeCommand.Execute((d.Id, true));
    }

    private void RejectDispute_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: FreezeDispute d } && DataContext is AdminViewModel vm)
            vm.ResolveDisputeCommand.Execute((d.Id, false));
    }

    private void AcceptApp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: AuthorApplication a } && DataContext is AdminViewModel vm)
            vm.ResolveApplicationCommand.Execute((a.Id, true));
    }

    private void RejectApp_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: AuthorApplication a } && DataContext is AdminViewModel vm)
            vm.ResolveApplicationCommand.Execute((a.Id, false));
    }

    private void RoleChange_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not AdminViewModel vm) return;
        if (sender is ComboBox cb && cb.SelectedIndex >= 0 && cb.Tag is User user)
        {
            var role = cb.SelectedIndex switch { 0 => UserRole.Reader, 1 => UserRole.Author, _ => UserRole.Admin };
            vm.ChangeRoleCommand.Execute((user.Id, role));
            cb.SelectedIndex = -1;
        }
    }

    private void ChangePwd_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: User user } && DataContext is AdminViewModel vm)
        {
            var dlg = new InputDialog("Сменить пароль", $"Новый пароль для {user.DisplayName}:");
            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result) && dlg.Result.Length >= 6)
                vm.ChangePasswordCommand.Execute((user.Id, dlg.Result));
        }
    }

    private void FreezeUser_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: User user } && DataContext is AdminViewModel vm)
        {
            var dlg = new InputDialog("Заморозить пользователя", "Причина заморозки:");
            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
                vm.FreezeUserCommand.Execute((user.Id, dlg.Result));
        }
    }

    private void UnfreezeBook_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Book book } && DataContext is AdminViewModel vm)
            vm.UnfreezeBookCommand.Execute(book.Id);
    }

    private void UnfreezeReview_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Review review } && DataContext is AdminViewModel vm)
            vm.UnfreezeReviewCommand.Execute(review.Id);
    }

    private void UnfreezeUser_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: User user } && DataContext is AdminViewModel vm)
            vm.UnfreezeUserCommand.Execute(user.Id);
    }
}
