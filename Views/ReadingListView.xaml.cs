using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ReadWriteApp.Models;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class ReadingListView : UserControl
{
    private bool _building;

    public ReadingListView()
    {
        InitializeComponent();
        DataContextChanged += OnContextChanged;
    }

    private void OnContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm) return;
        vm.Genres.CollectionChanged += (_, _) => BuildGenreCheckboxes(vm);
        BuildGenreCheckboxes(vm);
    }

    private void BuildGenreCheckboxes(ReadingListViewModel vm)
    {
        Dispatcher.Invoke(() =>
        {
            _building = true;
            GenresPanel.Children.Clear();
            foreach (var g in vm.Genres)
            {
                var cb = new CheckBox
                {
                    Content = g.Name,
                    IsChecked = vm.SelectedGenreIds.Contains(g.Id),
                    Margin = new Thickness(0, 0, 12, 0),
                    FontSize = 12,
                    Tag = g.Id
                };
                cb.Checked += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                cb.Unchecked += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                GenresPanel.Children.Add(cb);
            }
            _building = false;
        });
    }

    private void Tab_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm || sender is not TabControl tc) return;
        if (tc.SelectedItem is TabItem ti && ti.Tag is string tag && Enum.TryParse<ReadingListType>(tag, out var t))
            vm.ActiveTab = t;
    }

    private void Sort_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm) return;
        if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            vm.Sort = item.Tag?.ToString() ?? "title";
    }

    private void Move_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm) return;
        if (sender is ComboBox cb && cb.SelectedIndex > 0 && cb.Tag is Book book)
        {
            vm.MoveCommand.Execute((book, (ReadingListType)(cb.SelectedIndex - 1))); // 0 = плейсхолдер
        }
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm) return;
        if (sender is Button btn && btn.Tag is Book book)
            vm.RemoveCommand.Execute(book);
    }

    private void BookCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is not ReadingListViewModel vm) return;
        if (sender is Border b && b.Tag is Book book)
            vm.OpenBookCommand.Execute(book);
    }
}
