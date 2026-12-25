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

    public ObservableCollection<Bocker> Books { get; } = new();

    public ObservableCollection<Forlag> Publishers { get; } = new();

    public ObservableCollection<Kategorier> Categories { get; } = new();

    public ObservableCollection<AuthorOption> Authors { get; } = new();

    public ICommand AddBookCommand { get; }

    public string NewTitle { get; set; } = "";

    public string NewPrice { get; set; } = "";

    public string NewLanguage { get; set; } = "";

    public string NewPages { get; set; } = "";

    public string NewIsbn13 { get; set; } = "";

    public DateTime? NewPublicationDate { get; set; }

    public Forlag? SelectedPublisher { get; set; }

    public Kategorier? SelectedCategory { get; set; }

    public string NewAuthorFirstName { get; set; } = "";

    public string NewAuthorLastName { get; set; } = "";

    public DateTime? NewAuthorBirthDate { get; set; }

    public ICommand AddAuthorCommand { get; }

    public MainViewModel()
    {
        AddBookCommand = new RelayCommands(
            async _ => await AddBookAsync());

        AddAuthorCommand = new RelayCommands(
    async _ => await AddAuthorAsync());

        _ = LoadBooksAsync();

        _ = LoadBookOptionsAsync();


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

    private async Task LoadBookOptionsAsync()
    {
        using BokhandelContext context = new();

        List<Forlag> publishers =
            await context.Forlags.ToListAsync();

        List<Kategorier> categories =
            await context.Kategoriers.ToListAsync();

        List<Forfattare> authors =
            await context.Forfattares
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
                IsSelected = false
            });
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

    private async Task AddAuthorAsync()
    {
        string firstName = NewAuthorFirstName.Trim();
        string lastName = NewAuthorLastName.Trim();

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName))
        {
            MessageBox.Show("Ange förnamn och efternamn.");
            return;
        }

        if (!NewAuthorBirthDate.HasValue)
        {
            MessageBox.Show("Ange födelsedatum.");
            return;
        }

        DateOnly birthDate =
            DateOnly.FromDateTime(NewAuthorBirthDate.Value);

        using BokhandelContext context = new();

        bool authorExists = await context.Forfattares.AnyAsync(a =>
            a.Fornamn == firstName &&
            a.Efternamn == lastName &&
            a.Fodelsedatum == birthDate);

        if (authorExists)
        {
            MessageBox.Show(
                "En författare med samma namn och födelsedatum finns redan.",
                "Författaren finns redan",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        Forfattare author = new()
        {
            Fornamn = firstName,
            Efternamn = lastName,
            Fodelsedatum = birthDate
        };

        context.Forfattares.Add(author);

        await context.SaveChangesAsync();

        Authors.Add(new AuthorOption
        {
            Author = author,
            IsSelected = false
        });

        MessageBox.Show(
            $"Författaren {author.Fornamn} {author.Efternamn} har sparats!",
            "Författare tillagd",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}