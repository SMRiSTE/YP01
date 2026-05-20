using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ReadWriteApp.Models;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class AuthorView : UserControl
{
    private bool _building;

    public AuthorView()
    {
        InitializeComponent();
        DataContextChanged += OnContextChanged;
    }

    private void OnContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (DataContext is AuthorViewModel vm)
        {
            vm.AllGenres.CollectionChanged += (_, _) => BuildGenreCheckboxes(vm);
            vm.PropertyChanged += (_, pe) =>
            {
                if (pe.PropertyName == nameof(AuthorViewModel.IsEditing))
                    BuildGenreCheckboxes(vm);
            };
        }
    }

    private void BuildGenreCheckboxes(AuthorViewModel vm)
    {
        Dispatcher.Invoke(() =>
        {
            _building = true;
            GenresPanel.Children.Clear();
            foreach (var g in vm.AllGenres)
            {
                var cb = new CheckBox
                {
                    Content = g.Name,
                    IsChecked = vm.SelectedGenreIds.Contains(g.Id),
                    Margin = new Thickness(0, 0, 12, 4),
                    Tag = g.Id
                };
                cb.Checked += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                cb.Unchecked += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                GenresPanel.Children.Add(cb);
            }
            _building = false;
        });
    }

    private void PickCover_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif" };
        if (dlg.ShowDialog() == true && DataContext is AuthorViewModel vm)
            vm.CoverPath = dlg.FileName;
    }

    private void Dispute_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Book book && DataContext is AuthorViewModel vm)
        {
            var dlg = new InputDialog("Оспорить заморозку", "Обоснование:");
            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.Result))
                vm.DisputeCommand.Execute((book.Id, dlg.Result));
        }
    }
}
