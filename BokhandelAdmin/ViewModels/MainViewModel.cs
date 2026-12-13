using BokhandelAdmin.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace BokhandelAdmin.ViewModels;

internal class MainViewModel
{
    public ObservableCollection<Bocker> Books { get; }
        = new();

    public MainViewModel()
    {
        _ = LoadBooksAsync();
    }

    private async Task LoadBooksAsync()
    {
        using BokhandelContext context = new();

        List<Bocker> books =
            await context.Bockers.ToListAsync();

        foreach (Bocker book in books)
        {
            Books.Add(book);
        }
    }
}