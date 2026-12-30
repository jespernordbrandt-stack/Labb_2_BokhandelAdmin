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

public class AuthorViewModel : INotifyPropertyChanged
{
    private readonly Action<Forfattare> _onAuthorAdded;

    private bool _isBusy;
    private Forfattare? _selectedAuthor;

    private string _editAuthorFirstName = "";
    private string _editAuthorLastName = "";
    private DateTime? _editAuthorBirthDate;

    public ObservableCollection<AuthorOption> Authors { get; }

    public string NewAuthorFirstName { get; set; } = "";
    public string NewAuthorLastName { get; set; } = "";
    public DateTime? NewAuthorBirthDate { get; set; }

    public string EditAuthorFirstName
    {
        get => _editAuthorFirstName;
        set
        {
            _editAuthorFirstName = value;
            OnPropertyChanged();
        }
    }

    public string EditAuthorLastName
    {
        get => _editAuthorLastName;
        set
        {
            _editAuthorLastName = value;
            OnPropertyChanged();
        }
    }

    public DateTime? EditAuthorBirthDate
    {
        get => _editAuthorBirthDate;
        set
        {
            _editAuthorBirthDate = value;
            OnPropertyChanged();
        }
    }

    public Forfattare? SelectedAuthor
    {
        get => _selectedAuthor;

        set
        {
            if (_selectedAuthor == value)
                return;

            _selectedAuthor = value;
            OnPropertyChanged();

            if (value == null)
            {
                EditAuthorFirstName = "";
                EditAuthorLastName = "";
                EditAuthorBirthDate = null;
                return;
            }

            EditAuthorFirstName = value.Fornamn;
            EditAuthorLastName = value.Efternamn;

            EditAuthorBirthDate =
                value.Fodelsedatum.ToDateTime(TimeOnly.MinValue);
        }
    }

    public ICommand AddAuthorCommand { get; }
    public ICommand SaveAuthorCommand { get; }
    public ICommand DeleteAuthorCommand { get; }

    public AuthorViewModel(
        Action<Forfattare> onAuthorAdded,
        ObservableCollection<AuthorOption> authors)
    {
        _onAuthorAdded = onAuthorAdded;
        Authors = authors;

        AddAuthorCommand = new RelayCommands(
            async _ => await AddAuthorAsync());

        SaveAuthorCommand = new RelayCommands(
            async _ => await SaveAuthorAsync());

        DeleteAuthorCommand = new RelayCommands(
            async _ => await DeleteAuthorAsync());
    }

    private async Task AddAuthorAsync()
    {
        if (_isBusy)
            return;

        _isBusy = true;

        try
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

            bool exists = await context.Forfattares.AnyAsync(a =>
                a.Fornamn == firstName &&
                a.Efternamn == lastName &&
                a.Fodelsedatum == birthDate);

            if (exists)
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

            _onAuthorAdded(author);

            DataChanged.Notify();

            MessageBox.Show(
                $"Författaren {author.Fornamn} {author.Efternamn} har sparats!",
                "Författare tillagd",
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

    private async Task SaveAuthorAsync()
    {
        if (_isBusy || SelectedAuthor == null)
            return;

        string firstName = EditAuthorFirstName.Trim();
        string lastName = EditAuthorLastName.Trim();

        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            !EditAuthorBirthDate.HasValue)
        {
            MessageBox.Show("Fyll i alla författaruppgifter.");
            return;
        }

        DateOnly birthDate =
            DateOnly.FromDateTime(EditAuthorBirthDate.Value);

        int authorId = SelectedAuthor.Id;

        _isBusy = true;

        try
        {
            using BokhandelContext context = new();

            bool duplicate = await context.Forfattares.AnyAsync(a =>
                a.Id != authorId &&
                a.Fornamn == firstName &&
                a.Efternamn == lastName &&
                a.Fodelsedatum == birthDate);

            if (duplicate)
            {
                MessageBox.Show(
                    "En annan författare med samma uppgifter finns redan.",
                    "Dubblett",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Forfattare? author = await context.Forfattares
                .FirstOrDefaultAsync(a => a.Id == authorId);

            if (author == null)
            {
                MessageBox.Show("Författaren finns inte längre.");
                return;
            }

            author.Fornamn = firstName;
            author.Efternamn = lastName;
            author.Fodelsedatum = birthDate;

            await context.SaveChangesAsync();

            DataChanged.Notify();

            MessageBox.Show(
                "Författarens uppgifter har uppdaterats.",
                "Ändringar sparade",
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

    private async Task DeleteAuthorAsync()
    {
        if (_isBusy || SelectedAuthor == null)
            return;

        int authorId = SelectedAuthor.Id;

        _isBusy = true;

        try
        {
            using BokhandelContext context = new();

            Forfattare? author = await context.Forfattares
                .Include(a => a.Isbn13s)
                .FirstOrDefaultAsync(a => a.Id == authorId);

            if (author == null)
            {
                MessageBox.Show("Författaren finns inte längre.");
                return;
            }

            if (author.Isbn13s.Count > 0)
            {
                string titles = string.Join(
                    "\n",
                    author.Isbn13s.Select(b => $"• {b.Titel}"));

                MessageBox.Show(
                    $"Författaren är kopplad till följande böcker:\n\n" +
                    $"{titles}\n\n" +
                    "Ta bort eller ändra bokkopplingarna först.",
                    "Borttagning blockerad",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Vill du verkligen ta bort författaren?\n\n" +
                $"{author.Fornamn} {author.Efternamn}\n\n" +
                "Åtgärden kan inte ångras.",
                "Bekräfta borttagning",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result != MessageBoxResult.Yes)
                return;

            context.Forfattares.Remove(author);

            await context.SaveChangesAsync();

            SelectedAuthor = null;

            DataChanged.Notify();

            MessageBox.Show(
                "Författaren har tagits bort.",
                "Borttagning klar",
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

    public Task RefreshAsync()
    {
        if (SelectedAuthor != null)
        {
            AuthorOption? option = Authors.FirstOrDefault(
                a => a.Author.Id == SelectedAuthor.Id);

            SelectedAuthor = option?.Author;
        }

        return Task.CompletedTask;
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