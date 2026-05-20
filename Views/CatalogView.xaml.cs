using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ReadWriteApp.Models;
using ReadWriteApp.ViewModels;

namespace ReadWriteApp.Views;

public partial class CatalogView : UserControl
{
    private bool _building;

    public CatalogView()
    {
        InitializeComponent();
        DataContextChanged += OnContextChanged;
    }

    private void OnContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (DataContext is not CatalogViewModel vm) return;
        vm.Genres.CollectionChanged += (_, _) => BuildGenreCheckboxes(vm);
        BuildGenreCheckboxes(vm);
    }

    private void BuildGenreCheckboxes(CatalogViewModel vm)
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
                cb.Checked   += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                cb.Unchecked += (_, _) => { if (!_building) vm.ToggleGenre((int)cb.Tag); };
                GenresPanel.Children.Add(cb);
            }
            _building = false;
        });
    }

    private void BookCard_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border b && b.Tag is CatalogBookItem item && DataContext is CatalogViewModel vm)
            vm.OpenBookCommand.Execute(item.Book);
    }

    private void Sort_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (DataContext is not CatalogViewModel vm) return;
        if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            vm.Sort = item.Tag?.ToString() ?? "title";
    }

    private void AddToList_Changed(object sender, SelectionChangedEventArgs e)
    {
        // e.RemovedItems пустой при инициализации привязки — пропускаем
        if (e.RemovedItems.Count == 0) return;
        if (DataContext is not CatalogViewModel vm) return;
        if (sender is ComboBox cb && cb.SelectedIndex > 0 &&
            cb.DataContext is CatalogBookItem item)
        {
            var type = (ReadingListType)(cb.SelectedIndex - 1);
            item.ListIndex = cb.SelectedIndex;
            vm.AddToListCommand.Execute((item, type));
        }
    }
}
