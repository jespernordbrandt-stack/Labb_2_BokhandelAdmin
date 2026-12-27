using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using BokhandelAdmin.UIModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

public class BookManagementViewModel : INotifyPropertyChanged
{
    private readonly ObservableCollection<Bocker> _books;
    private Bocker? _selectedBook;
    private bool _isBusy;

    public ObservableCollection<Bocker> Books => _books;
    public ObservableCollection<Forlag> Publishers { get; } = new();
    public ObservableCollection<Kategorier> Categories { get; } = new();
    public ObservableCollection<AuthorOption> Authors { get; } = new();

    public ICommand SaveBookCommand { get; }
    public ICommand DeleteBookCommand { get; }

    public string EditTitle { get; set; } = "";
    public string EditPrice { get; set; } = "";
    public string EditPages { get; set; } = "";
    public string EditLanguage { get; set; } = "";
    public DateTime? EditPublicationDate { get; set; }

    public Forlag? EditPublisher { get; set; }
    public Kategorier? EditCategory { get; set; }

    public Bocker? SelectedBook
    {
        get => _selectedBook;
        set
        {
            if (_selectedBook == value)
                return;

            _selectedBook = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedIsbn));

            ClearEditor();
            _ = LoadSelectedBookAsync();
        }
    }

    public string SelectedIsbn => SelectedBook?.Isbn13 ?? "";

    public BookManagementViewModel(
        ObservableCollection<Bocker> books)
    {
        _books = books;

        SaveBookCommand = new RelayCommands(
            async _ => await SaveBookAsync());

        DeleteBookCommand = new RelayCommands(
            async _ => await DeleteBookAsync());

        _ = LoadOptionsAsync();
    }

    private async Task LoadOptionsAsync()
    {
        try
        {
            using BokhandelContext context = new();

            var publishers = await context.Forlags
                .AsNoTracking()
                .OrderBy(p => p.Namn)
                .ToListAsync();

            var categories = await context.Kategoriers
                .AsNoTracking()
                .OrderBy(c => c.KategoriNamn)
                .ToListAsync();

            var authors = await context.Forfattares
                .AsNoTracking()
                .OrderBy(a => a.Efternamn)
                .ThenBy(a => a.Fornamn)
                .ToListAsync();

            Publishers.Clear();
            Categories.Clear();
            Authors.Clear();

            foreach (var publisher in publishers)
                Publishers.Add(publisher);

            foreach (var category in categories)
                Categories.Add(category);

            foreach (var author in authors)
            {
                Authors.Add(new AuthorOption
                {
                    Author = author,
                    IsSelected = false
                });
            }

            await LoadSelectedBookAsync();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ClearEditor()
    {
        EditTitle = "";
        EditPrice = "";
        EditPages = "";
        EditLanguage = "";
        EditPublicationDate = null;
        EditPublisher = null;
        EditCategory = null;

        foreach (var author in Authors)
            author.IsSelected = false;

        NotifyEditor();
    }

    private void NotifyEditor()
    {
        OnPropertyChanged(nameof(EditTitle));
        OnPropertyChanged(nameof(EditPrice));
        OnPropertyChanged(nameof(EditPages));
        OnPropertyChanged(nameof(EditLanguage));
        OnPropertyChanged(nameof(EditPublicationDate));
        OnPropertyChanged(nameof(EditPublisher));
        OnPropertyChanged(nameof(EditCategory));
    }

    private async Task LoadSelectedBookAsync()
    {
        string? isbn = SelectedBook?.Isbn13;

        if (isbn == null)
            return;

        try
        {
            using BokhandelContext context = new();

            Bocker? book = await context.Bockers
                .AsNoTracking()
                .Include(b => b.Forfattares)
                .FirstOrDefaultAsync(b => b.Isbn13 == isbn);

            if (book == null || SelectedBook?.Isbn13 != isbn)
                return;

            EditTitle = book.Titel;
            EditPrice = book.Pris.ToString("0.00");
            EditPages = book.AntalSidor?.ToString() ?? "";
            EditLanguage = book.Sprak;

            EditPublicationDate = book.Utgivningsdatum.HasValue
                ? book.Utgivningsdatum.Value.ToDateTime(TimeOnly.MinValue)
                : null;

            EditPublisher = Publishers.FirstOrDefault(
                p => p.ForlagId == book.ForlagId);

            EditCategory = Categories.FirstOrDefault(
                c => c.KategoriId == book.KategoriId);

            var authorIds = book.Forfattares
                .Select(a => a.Id)
                .ToHashSet();

            foreach (var option in Authors)
                option.IsSelected = authorIds.Contains(option.Author.Id);

            // Bygg om listan så att kryssrutornas värden uppdateras.
            var options = Authors.ToList();
            Authors.Clear();

            foreach (var option in options)
                Authors.Add(option);

            NotifyEditor();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private async Task SaveBookAsync()
    {
        if (_isBusy || SelectedBook == null)
            return;

        string isbn = SelectedBook.Isbn13;
        string title = EditTitle.Trim();

        if (string.IsNullOrWhiteSpace(title) || title.Length > 200)
        {
            MessageBox.Show("Ange en titel på högst 200 tecken.");
            return;
        }

        if (!decimal.TryParse(EditPrice, out decimal price) ||
            price <= 0 || price > 99999999.99m)
        {
            MessageBox.Show("Ange ett giltigt pris.");
            return;
        }

        if (!int.TryParse(EditPages, out int pages) || pages <= 0)
        {
            MessageBox.Show("Ange ett giltigt sidantal.");
            return;
        }

        if (EditLanguage != "Svenska" && EditLanguage != "Engelska")
        {
            MessageBox.Show("Välj ett språk.");
            return;
        }

        if (EditPublisher == null || EditCategory == null)
        {
            MessageBox.Show("Välj förlag och kategori.");
            return;
        }

        List<int> authorIds = Authors
            .Where(a => a.IsSelected)
            .Select(a => a.Author.Id)
            .Distinct()
            .ToList();

        if (authorIds.Count == 0)
        {
            MessageBox.Show("Välj minst en författare.");
            return;
        }

        _isBusy = true;

        try
        {
            using BokhandelContext context = new();

            Bocker? book = await context.Bockers
                .Include(b => b.Forfattares)
                .FirstOrDefaultAsync(b => b.Isbn13 == isbn);

            if (book == null)
            {
                MessageBox.Show("Boken finns inte längre.");
                return;
            }

            List<Forfattare> selectedAuthors =
                await context.Forfattares
                    .Where(a => authorIds.Contains(a.Id))
                    .ToListAsync();

            if (selectedAuthors.Count != authorIds.Count)
            {
                MessageBox.Show("En vald författare saknas i databasen.");
                return;
            }

            book.Titel = title;
            book.Pris = price;
            book.AntalSidor = pages;
            book.Sprak = EditLanguage;

            book.Utgivningsdatum = EditPublicationDate.HasValue
                ? DateOnly.FromDateTime(EditPublicationDate.Value)
                : null;

            book.ForlagId = EditPublisher.ForlagId;
            book.KategoriId = EditCategory.KategoriId;

            book.Forfattares.Clear();

            foreach (Forfattare author in selectedAuthors)
                book.Forfattares.Add(author);

            await context.SaveChangesAsync();
            DataChanged.Notify();

            // Uppdatera boklistan med de sparade värdena.
            int index = Books.IndexOf(SelectedBook);

            if (index >= 0)
                Books[index] = book;

            SelectedBook = book;

            MessageBox.Show(
                $"Ändringarna för '{title}' har sparats.",
                "Bok uppdaterad",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _isBusy = false;
        }
    }

    public async Task RefreshAsync()
    {
        await LoadOptionsAsync();
    }

    private async Task DeleteBookAsync()
    {
        if (_isBusy || SelectedBook == null)
            return;

        string isbn = SelectedBook.Isbn13;
        string title = SelectedBook.Titel;

        _isBusy = true;

        try
        {
            using BokhandelContext context = new();

            bool inStock = await context.LagerSaldos
                .AnyAsync(s => s.Isbn13 == isbn);

            bool inOrders = await context.Orderraders
                .AnyAsync(o => o.Isbn13 == isbn);

            if (inStock || inOrders)
            {
                MessageBox.Show(
                    "Boken kan inte tas bort eftersom den finns " +
                    "i lager eller förekommer i orderhistoriken.",
                    "Borttagning blockerad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Vill du verkligen ta bort boken?\n\n" +
                $"Titel: {title}\n" +
                $"ISBN: {isbn}\n\n" +
                "Åtgärden kan inte ångras.",
                "Bekräfta borttagning",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result != MessageBoxResult.Yes)
                return;

            await using var transaction =
                await context.Database.BeginTransactionAsync();

            // Kontrollera relationerna igen innan borttagning.
            if (await context.LagerSaldos.AnyAsync(s => s.Isbn13 == isbn) ||
                await context.Orderraders.AnyAsync(o => o.Isbn13 == isbn))
            {
                MessageBox.Show("Bokens kopplingar har ändrats. Försök igen.");
                return;
            }

            Bocker? book = await context.Bockers
                .Include(b => b.Forfattares)
                .FirstOrDefaultAsync(b => b.Isbn13 == isbn);

            if (book == null)
            {
                MessageBox.Show("Boken finns inte längre.");
                return;
            }

            // Ta bort kopplingarna, inte författarna.
            book.Forfattares.Clear();

            await context.SaveChangesAsync();

            context.Bockers.Remove(book);
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            Bocker? displayedBook =
                Books.FirstOrDefault(b => b.Isbn13 == isbn);

            if (displayedBook != null)
                Books.Remove(displayedBook);

            SelectedBook = null;

            MessageBox.Show(
                $"Boken '{title}' har tagits bort.",
                "Bok borttagen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            _isBusy = false;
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