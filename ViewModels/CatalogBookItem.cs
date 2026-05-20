using ReadWriteApp.Models;

namespace ReadWriteApp.ViewModels;

public class CatalogBookItem : BaseViewModel
{
    private int _listIndex;

    public Book Book { get; }

    // 0 = не в списке (плейсхолдер), 1-4 = Reading/Planned/Completed/Abandoned
    public int ListIndex
    {
        get => _listIndex;
        set => Set(ref _listIndex, value);
    }

    public CatalogBookItem(Book book, ReadingListType? status)
    {
        Book = book;
        _listIndex = status.HasValue ? (int)status.Value + 1 : 0;
    }
}
