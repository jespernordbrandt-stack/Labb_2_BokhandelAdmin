using BokhandelAdmin.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BokhandelAdmin.ViewModels;

public class InventoryViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Butiker> Stores { get; } = new();

    public ObservableCollection<LagerSaldo> Inventory { get; } = new();

    private Butiker? _selectedStore;

    public Butiker? SelectedStore
    {
        get => _selectedStore;

        set
        {
            if (_selectedStore == value)
            {
                return;
            }

            _selectedStore = value;
            OnPropertyChanged();

            _ = LoadInventoryAsync();
        }
    }

    public InventoryViewModel()
    {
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

            Stores.Clear();

            foreach (Butiker store in stores)
            {
                Stores.Add(store);
            }

            if (Stores.Count > 0)
            {
                SelectedStore = Stores[0];
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kunde inte hämta butiker:\n{ex.Message}");
        }
    }

    private async Task LoadInventoryAsync()
    {
        if (SelectedStore == null)
        {
            Inventory.Clear();
            return;
        }

        int storeId = SelectedStore.ButikId;

        try
        {
            using BokhandelContext context = new();

            List<LagerSaldo> inventory = await context.LagerSaldos
                .AsNoTracking()
                .Include(s => s.Isbn13Navigation)
                .Where(s => s.ButikId == storeId)
                .OrderBy(s => s.Isbn13Navigation.Titel)
                .ToListAsync();

            // Visa inte resultatet om användaren redan bytt butik.
            if (SelectedStore?.ButikId != storeId)
            {
                return;
            }

            Inventory.Clear();

            foreach (LagerSaldo item in inventory)
            {
                Inventory.Add(item);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kunde inte hämta lagersaldo:\n{ex.Message}");
        }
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