using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

internal class MainViewModel
{
    private bool _isAddingBook;

    public ObservableCollection<Bocker> Books { get; }
        = new();

    public MainViewModel()
    {
        AddBookCommand = new RelayCommands(
            async _ => await AddBookAsync());

        _ = LoadBooksAsync();

        _ = LoadBookOptionsAsync();
    }

    public string NewTitle { get; set; } = "";

    public string NewPrice { get; set; } = "";

    public string NewLanguage { get; set; } = "";

    public string NewPages { get; set; } = "";

    public string NewIsbn13 { get; set; } = "";

    public DateOnly? NewPublicationDate { get; set; }

    public ICommand AddBookCommand { get; }

    public ObservableCollection<Forlag> Publishers { get; }
    = new();

    public ObservableCollection<Kategorier> Categories { get; }
        = new();

    public Forlag? SelectedPublisher { get; set; }

    public Kategorier? SelectedCategory { get; set; }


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

    private async Task LoadBookOptionsAsync()
    {
        using BokhandelContext context = new();

        List<Forlag> publishers =
            await context.Forlags.ToListAsync();

        List<Kategorier> categories =
            await context.Kategoriers.ToListAsync();

        Publishers.Clear();
        Categories.Clear();

        foreach (Forlag publisher in publishers)
        {
            Publishers.Add(publisher);
        }

        foreach (Kategorier category in categories)
        {
            Categories.Add(category);
        }
    }

    private async Task AddBookAsync()
    {
        if (_isAddingBook)
        {
            return;
        }

        _isAddingBook = true;

        try
        {
            string isbn = NewIsbn13.Trim();
            string title = NewTitle.Trim();

            if (isbn.Length != 13 || !isbn.All(char.IsDigit))
            {
                MessageBox.Show(
                    "ISBN must contain exactly 13 digits.",
                    "Invalid ISBN",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            if (!decimal.TryParse(NewPrice, out decimal price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }

            if (!int.TryParse(NewPages, out int pages) || pages <= 0)
            {
                MessageBox.Show("Please enter a valid number of pages.");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewLanguage))
            {
                MessageBox.Show("Please select a language.");
                return;
            }

            if (SelectedPublisher == null || SelectedCategory == null)
            {
                MessageBox.Show("Please select a publisher and category.");
                return;
            }

            using BokhandelContext context = new();

            bool exists = await context.Bockers
                .AnyAsync(b => b.Isbn13 == isbn);

            if (exists)
            {
                MessageBox.Show(
                    $"A book with ISBN {isbn} already exists.",
                    "ISBN Already Exists",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Bocker book = new()
            {
                Isbn13 = isbn,
                Titel = title,
                Pris = price,
                Sprak = NewLanguage,
                AntalSidor = pages,
                Utgivningsdatum = NewPublicationDate,
                ForlagId = SelectedPublisher.ForlagId,
                KategoriId = SelectedCategory.KategoriId
            };

            context.Bockers.Add(book);

            await context.SaveChangesAsync();

            Books.Add(book);

            MessageBox.Show(
                $"Book added successfully!\n\n" +
                $"Title: {book.Titel}\n" +
                $"ISBN: {book.Isbn13}\n" +
                $"Price: {book.Pris:C}\n" +
                $"Language: {book.Sprak}\n" +
                $"Pages: {book.AntalSidor}\n" +
                $"Publisher: {SelectedPublisher.Namn}\n" +
                $"Category: {SelectedCategory.KategoriNamn}",
                "Add Successful",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (DbUpdateException ex)
        {
            MessageBox.Show(
                $"Database error:\n{ex.InnerException?.Message ?? ex.Message}",
                "Save Failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _isAddingBook = false;
        }
    }
}