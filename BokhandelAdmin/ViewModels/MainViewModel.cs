using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using BokhandelAdmin.UIModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

internal class MainViewModel
{
    private bool _isAddingBook;
    private bool _isRefreshing;
    private bool _refreshPending;

    // Samlingar
    public ObservableCollection<Bocker> Books { get; } = new();

    public ObservableCollection<Forlag> Publishers { get; } = new();

    public ObservableCollection<Kategorier> Categories { get; } = new();

    public ObservableCollection<AuthorOption> Authors { get; } = new();

    // ViewModels
    public AuthorViewModel AuthorEditor { get; }

    public InventoryViewModel InventoryEditor { get; }

    public BookManagementViewModel BookEditor { get; }

    public BookInformationViewModel BookInformation { get; }

    // Commands
    public ICommand AddBookCommand { get; }

    public ICommand RefreshAllCommand { get; }

    // Bokformulär
    public string NewTitle { get; set; } = "";

    public string NewPrice { get; set; } = "";

    public string NewLanguage { get; set; } = "";

    public string NewPages { get; set; } = "";

    public string NewIsbn13 { get; set; } = "";

    public DateTime? NewPublicationDate { get; set; }

    public Forlag? SelectedPublisher { get; set; }

    public Kategorier? SelectedCategory { get; set; }

    public MainViewModel()
    {
        AddBookCommand = new RelayCommands(
            async _ => await AddBookAsync());

        RefreshAllCommand = new RelayCommands(
            async _ => await RefreshAllAsync());

        AuthorEditor = new AuthorViewModel(author =>
        {
            Authors.Add(new AuthorOption
            {
                Author = author,
                IsSelected = false
            });
        });

        InventoryEditor = new InventoryViewModel();

        BookEditor = new BookManagementViewModel(Books);

        BookInformation = new BookInformationViewModel();

        DataChanged.Changed += OnDataChanged;

        _ = RefreshAllAsync();
    }

    private void OnDataChanged()
    {
        _ = RefreshAllAsync();
    }

    private async Task RefreshAllAsync()
    {
        if (_isRefreshing)
        {
            _refreshPending = true;
            return;
        }

        _isRefreshing = true;

        try
        {
            do
            {
                _refreshPending = false;

                await LoadBooksAsync();
                await LoadBookOptionsAsync();

                await AuthorEditor.RefreshAsync();
                await BookEditor.RefreshAsync();
                await InventoryEditor.RefreshAsync();
                await BookInformation.RefreshAsync();

            } while (_refreshPending);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Kunde inte uppdatera informationen:\n{ex.Message}",
                "Uppdateringsfel",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _isRefreshing = false;
        }
    }

    private async Task LoadBooksAsync()
    {
        using BokhandelContext context = new();

        List<Bocker> books = await context.Bockers
            .AsNoTracking()
            .Include(b => b.Forfattares)
            .OrderBy(b => b.Titel)
            .ToListAsync();

        Books.Clear();

        foreach (Bocker book in books)
        {
            Books.Add(book);
        }
    }

    private async Task LoadBookOptionsAsync()
    {
        HashSet<int> selectedAuthorIds = Authors
            .Where(a => a.IsSelected)
            .Select(a => a.Author.Id)
            .ToHashSet();

        int? selectedPublisherId = SelectedPublisher?.ForlagId;
        int? selectedCategoryId = SelectedCategory?.KategoriId;

        using BokhandelContext context = new();

        List<Forlag> publishers = await context.Forlags
            .AsNoTracking()
            .OrderBy(p => p.Namn)
            .ToListAsync();

        List<Kategorier> categories = await context.Kategoriers
            .AsNoTracking()
            .OrderBy(c => c.KategoriNamn)
            .ToListAsync();

        List<Forfattare> authors = await context.Forfattares
            .AsNoTracking()
            .OrderBy(a => a.Efternamn)
            .ThenBy(a => a.Fornamn)
            .ToListAsync();

        Publishers.Clear();
        Categories.Clear();
        Authors.Clear();

        foreach (Forlag publisher in publishers)
        {
            Publishers.Add(publisher);
        }

        foreach (Kategorier category in categories)
        {
            Categories.Add(category);
        }

        foreach (Forfattare author in authors)
        {
            Authors.Add(new AuthorOption
            {
                Author = author,
                IsSelected = selectedAuthorIds.Contains(author.Id)
            });
        }

        SelectedPublisher = Publishers.FirstOrDefault(
            p => p.ForlagId == selectedPublisherId);

        SelectedCategory = Categories.FirstOrDefault(
            c => c.KategoriId == selectedCategoryId);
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

            List<int> selectedAuthorIds = Authors
                .Where(a => a.IsSelected)
                .Select(a => a.Author.Id)
                .Distinct()
                .ToList();

            if (selectedAuthorIds.Count == 0)
            {
                MessageBox.Show(
                    "Please select at least one author.",
                    "No Author Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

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

            List<Forfattare> selectedAuthors =
                await context.Forfattares
                    .Where(a => selectedAuthorIds.Contains(a.Id))
                    .ToListAsync();

            if (selectedAuthors.Count != selectedAuthorIds.Count)
            {
                MessageBox.Show(
                    "One or more selected authors no longer exist in the database.",
                    "Author Error",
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

                Utgivningsdatum = NewPublicationDate.HasValue
                    ? DateOnly.FromDateTime(NewPublicationDate.Value)
                    : null,

                ForlagId = SelectedPublisher.ForlagId,
                KategoriId = SelectedCategory.KategoriId
            };

            foreach (Forfattare author in selectedAuthors)
            {
                book.Forfattares.Add(author);
            }

            context.Bockers.Add(book);

            await context.SaveChangesAsync();

            Books.Add(book);

            DataChanged.Notify();

            string authorNames = string.Join(
                ", ",
                selectedAuthors.Select(a => $"{a.Fornamn} {a.Efternamn}"));

            MessageBox.Show(
                $"Book added successfully!\n\n" +
                $"Title: {book.Titel}\n" +
                $"ISBN: {book.Isbn13}\n" +
                $"Price: {book.Pris:C}\n" +
                $"Language: {book.Sprak}\n" +
                $"Pages: {book.AntalSidor}\n" +
                $"Publisher: {SelectedPublisher.Namn}\n" +
                $"Category: {SelectedCategory.KategoriNamn}\n" +
                $"Publication date: {book.Utgivningsdatum?.ToString() ?? "Not specified"}\n" +
                $"Authors: {authorNames}",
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