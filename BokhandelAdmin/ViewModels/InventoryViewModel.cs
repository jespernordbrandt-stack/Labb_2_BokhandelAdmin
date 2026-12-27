using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

public class InventoryViewModel : INotifyPropertyChanged
{
    private bool _isUpdatingInventory;
    private Butiker? _selectedStore;
    private int _loadVersion;

    public ObservableCollection<Butiker> Stores { get; } = new();
    public ObservableCollection<Bocker> AvailableBooks { get; } = new();
    public ObservableCollection<LagerSaldo> Inventory { get; } = new();

    public ICommand AddStockCommand { get; }
    public ICommand RemoveStockCommand { get; }

    public Bocker? SelectedBook { get; set; }
    public LagerSaldo? SelectedInventoryItem { get; set; }

    public string StockQuantity { get; set; } = "1";

    public Butiker? SelectedStore
    {
        get => _selectedStore;
        set
        {
            if (_selectedStore == value)
                return;

            _selectedStore = value;
            OnPropertyChanged();

            Inventory.Clear();
            SelectedInventoryItem = null;

            _ = LoadInventoryAsync();
        }
    }

    public InventoryViewModel()
    {
        AddStockCommand = new RelayCommands(
            async _ => await AddStockAsync());

        RemoveStockCommand = new RelayCommands(
            async _ => await RemoveStockAsync());

        _ = LoadStoresAsync();
    }

    private async Task LoadStoresAsync()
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
                .OrderBy(b => b.Titel)
                .ToListAsync();

            Stores.Clear();
            AvailableBooks.Clear();

            foreach (Butiker store in stores)
                Stores.Add(store);

            foreach (Bocker book in books)
                AvailableBooks.Add(book);

            if (Stores.Count > 0)
                SelectedStore = Stores[0];
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task LoadInventoryAsync()
    {
        int version = ++_loadVersion;

        if (SelectedStore == null)
        {
            Inventory.Clear();
            return;
        }

        int storeId = SelectedStore.ButikId;

        try
        {
            using BokhandelContext context = new();

            List<LagerSaldo> items = await context.LagerSaldos
                .AsNoTracking()
                .Include(s => s.Isbn13Navigation)
                .Where(s => s.ButikId == storeId)
                .OrderBy(s => s.Isbn13Navigation.Titel)
                .ToListAsync();

            if (version != _loadVersion ||
                SelectedStore?.ButikId != storeId)
                return;

            Inventory.Clear();

            foreach (LagerSaldo item in items)
                Inventory.Add(item);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private bool TryGetQuantity(out int quantity)
    {
        if (!int.TryParse(StockQuantity, out quantity) ||
            quantity <= 0)
        {
            MessageBox.Show(
                "Ange ett heltal större än 0.",
                "Ogiltigt antal",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return false;
        }

        return true;
    }

    private async Task AddStockAsync()
    {
        if (_isUpdatingInventory)
            return;

        if (SelectedStore == null || SelectedBook == null)
        {
            MessageBox.Show("Välj butik och bok.");
            return;
        }

        if (!TryGetQuantity(out int quantity))
            return;

        int storeId = SelectedStore.ButikId;
        string storeName = SelectedStore.ButiksNamn;
        string isbn = SelectedBook.Isbn13;
        string title = SelectedBook.Titel;

        _isUpdatingInventory = true;

        try
        {
            using BokhandelContext context = new();

            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            LagerSaldo? stock = await context.LagerSaldos
                .FirstOrDefaultAsync(s =>
                    s.ButikId == storeId &&
                    s.Isbn13 == isbn);

            if (stock == null)
            {
                stock = new LagerSaldo
                {
                    ButikId = storeId,
                    Isbn13 = isbn,
                    Antal = quantity
                };

                context.LagerSaldos.Add(stock);
            }
            else
            {
                stock.Antal = checked(stock.Antal + quantity);
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            MessageBox.Show(
                $"{quantity} exemplar har lagts till.\n\n" +
                $"Butik: {storeName}\n" +
                $"Bok: {title}\n" +
                $"ISBN: {isbn}\n" +
                $"Nytt lagersaldo: {stock.Antal}",
                "Lager uppdaterat",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadInventoryAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _isUpdatingInventory = false;
        }
    }

    public async Task RefreshAsync()
    {
        await LoadInventoryAsync();
    }

    private async Task RemoveStockAsync()
    {
        if (_isUpdatingInventory)
            return;

        if (SelectedStore == null ||
            SelectedInventoryItem == null)
        {
            MessageBox.Show("Välj en bok i lagerlistan.");
            return;
        }

        if (!TryGetQuantity(out int quantity))
            return;

        int storeId = SelectedStore.ButikId;
        string storeName = SelectedStore.ButiksNamn;
        string isbn = SelectedInventoryItem.Isbn13;
        string title = SelectedInventoryItem.Isbn13Navigation.Titel;

        _isUpdatingInventory = true;

        try
        {
            using BokhandelContext context = new();

            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            LagerSaldo? stock = await context.LagerSaldos
                .FirstOrDefaultAsync(s =>
                    s.ButikId == storeId &&
                    s.Isbn13 == isbn);

            if (stock == null || stock.Antal < quantity)
            {
                MessageBox.Show(
                    "Det finns inte tillräckligt många exemplar i lagret.",
                    "Otillräckligt lagersaldo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            int remaining = stock.Antal - quantity;

            MessageBoxResult confirmation = MessageBox.Show(
                $"Vill du verkligen ta bort dessa exemplar?\n\n" +
                $"Butik: {storeName}\n" +
                $"Bok: {title}\n" +
                $"ISBN: {isbn}\n" +
                $"Antal att ta bort: {quantity}\n" +
                $"Nuvarande saldo: {stock.Antal}\n" +
                $"Saldo efter ändring: {remaining}",
                "Bekräfta borttagning",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (confirmation != MessageBoxResult.Yes)
                return;

            if (remaining == 0)
            {
                context.LagerSaldos.Remove(stock);
            }
            else
            {
                stock.Antal = remaining;
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            MessageBox.Show(
                $"{quantity} exemplar har tagits bort från {storeName}.",
                "Lager uppdaterat",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            SelectedInventoryItem = null;
            await LoadInventoryAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _isUpdatingInventory = false;
        }
    }

    private static void ShowError(Exception ex)
    {
        MessageBox.Show(
            $"Ett fel uppstod:\n{ex.InnerException?.Message ?? ex.Message}",
            "Databasfel",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}