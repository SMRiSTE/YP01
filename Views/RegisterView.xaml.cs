using System.Windows.Controls;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class RegisterView : UserControl
{
    public RegisterView() => InitializeComponent();
    private void PwdBox_Changed(object sender, System.Windows.RoutedEventArgs e)
    { if (DataContext is RegisterViewModel vm) vm.Password = PwdBox.Password; }
    private void ConfirmPwdBox_Changed(object sender, System.Windows.RoutedEventArgs e)
    { if (DataContext is RegisterViewModel vm) vm.ConfirmPassword = ConfirmPwdBox.Password; }
}
