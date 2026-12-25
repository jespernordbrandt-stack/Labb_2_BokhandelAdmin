using BokhandelAdmin.Models;

namespace BokhandelAdmin.ViewModels;

public class AuthorOption
{
    public Forfattare Author { get; set; } = null!;

    public bool IsSelected { get; set; }

    public string DisplayName =>
        $"{Author.Fornamn} {Author.Efternamn}";
}