using BokhandelAdmin.Commands;
using BokhandelAdmin.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Input;

namespace BokhandelAdmin.ViewModels;

public class AuthorViewModel
{
    private readonly Action<Forfattare> _onAuthorAdded;
    private bool _isAddingAuthor;

    public string NewAuthorFirstName { get; set; } = "";

    public string NewAuthorLastName { get; set; } = "";

    public DateTime? NewAuthorBirthDate { get; set; }

    public ICommand AddAuthorCommand { get; }

    public AuthorViewModel(Action<Forfattare> onAuthorAdded)
    {
        _onAuthorAdded = onAuthorAdded;

        AddAuthorCommand = new RelayCommands(
            async _ => await AddAuthorAsync());
    }

    private async Task AddAuthorAsync()
    {
        if (_isAddingAuthor)
        {
            return;
        }

        _isAddingAuthor = true;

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

            _onAuthorAdded(author);

            MessageBox.Show(
                $"Författaren {author.Fornamn} {author.Efternamn} har sparats!",
                "Författare tillagd",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (DbUpdateException ex)
        {
            MessageBox.Show(
                $"Kunde inte spara författaren:\n" +
                $"{ex.InnerException?.Message ?? ex.Message}",
                "Databasfel",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _isAddingAuthor = false;
        }
    }

    public Task RefreshAsync()
    {
        return Task.CompletedTask;
    }

}