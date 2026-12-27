using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using BokhandelAdmin.UIModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

public class BookInformationViewModel
{
    public ObservableCollection<BookInformationRow> Books { get; } = new();

    public ObservableCollection<StoreFilterOption> StoreFilters { get; }
        = new();

    public ICollectionView FilteredBooks { get; }

    public ICommand RefreshCommand { get; }

    public BookInformationViewModel()
    {
        FilteredBooks = CollectionViewSource.GetDefaultView(Books);
        FilteredBooks.Filter = FilterBook;

        RefreshCommand = new RelayCommands(
            async _ => await LoadBooksAsync());

        _ = LoadBooksAsync();
    }

    private bool FilterBook(object item)
    {
        if (item is not BookInformationRow book)
            return false;

        List<int> selectedStoreIds = StoreFilters
            .Where(s => s.IsSelected && s.StoreId.HasValue)
            .Select(s => s.StoreId!.Value)
            .ToList();

        bool includeWithoutStore = StoreFilters.Any(s =>
            s.IsSelected && !s.StoreId.HasValue);

        if (book.StoreIds.Count == 0)
            return includeWithoutStore;

        return book.StoreIds.Any(id => selectedStoreIds.Contains(id));
    }

    private void RefreshFilter()
    {
        FilteredBooks.Refresh();
    }

    public async Task RefreshAsync()
    {
        await LoadBooksAsync();
    }

    private async Task LoadBooksAsync()
    {
        try
        {
            using BokhandelContext context = new();

            List<Butiker> stores = await context.Butikers
                .AsNoTracking()
                .OrderBy(s => s.ButiksNamn)
                .ToListAsync();

            List<Bocker> books = await context.Bockers
                .AsNoTracking()
                .Include(b => b.Forfattares)
                .Include(b => b.Forlag)
                .Include(b => b.Kategori)
                .OrderBy(b => b.Titel)
                .ToListAsync();

            List<LagerSaldo> stock = await context.LagerSaldos
                .AsNoTracking()
                .Include(s => s.Butik)
                .ToListAsync();

            // Behåll användarens filterval vid uppdatering.
            Dictionary<int, bool> previousSelections = StoreFilters
                .Where(s => s.StoreId.HasValue)
                .ToDictionary(
                    s => s.StoreId!.Value,
                    s => s.IsSelected);

            bool withoutStoreSelected =
                StoreFilters.FirstOrDefault(s => !s.StoreId.HasValue)
                    ?.IsSelected ?? true;

            foreach (StoreFilterOption option in StoreFilters)
                option.PropertyChanged -= StoreFilterChanged;

            StoreFilters.Clear();

            foreach (Butiker store in stores)
            {
                bool isSelected = true;

                if (previousSelections.TryGetValue(
                    store.ButikId, out bool previousValue))
                {
                    isSelected = previousValue;
                }

                StoreFilterOption option = new()
                {
                    StoreId = store.ButikId,
                    Name = store.ButiksNamn,
                    IsSelected = isSelected
                };

                option.PropertyChanged += StoreFilterChanged;
                StoreFilters.Add(option);
            }

            StoreFilterOption withoutStore = new()
            {
                StoreId = null,
                Name = "Utan butik",
                IsSelected = withoutStoreSelected
            };

            withoutStore.PropertyChanged += StoreFilterChanged;
            StoreFilters.Add(withoutStore);

            Books.Clear();

            foreach (Bocker book in books)
            {
                List<LagerSaldo> bookStock = stock
                    .Where(s => s.Isbn13 == book.Isbn13)
                    .ToList();

                string authors = string.Join(
                    ", ",
                    book.Forfattares
                        .OrderBy(a => a.Efternamn)
                        .Select(a => $"{a.Fornamn} {a.Efternamn}"));

                string storeNames = string.Join(
                    ", ",
                    bookStock
                        .Select(s => s.Butik.ButiksNamn)
                        .Distinct()
                        .OrderBy(name => name));

                Books.Add(new BookInformationRow
                {
                    Isbn13 = book.Isbn13,
                    Title = book.Titel,

                    Authors = string.IsNullOrEmpty(authors)
                        ? "Ingen författare"
                        : authors,

                    Category = book.Kategori.KategoriNamn,
                    Publisher = book.Forlag.Namn,
                    Language = book.Sprak,
                    Price = book.Pris,
                    Pages = book.AntalSidor,
                    PublicationDate = book.Utgivningsdatum,

                    Stores = string.IsNullOrEmpty(storeNames)
                        ? "Inte lagerförd"
                        : storeNames,

                    StoreIds = bookStock
                        .Select(s => s.ButikId)
                        .Distinct()
                        .ToList(),

                    TotalStock = bookStock.Sum(s => s.Antal)
                });
            }

            RefreshFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kunde inte hämta bokinformation:\n{ex.Message}",
                "Databasfel",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void StoreFilterChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StoreFilterOption.IsSelected))
            RefreshFilter();
    }
}