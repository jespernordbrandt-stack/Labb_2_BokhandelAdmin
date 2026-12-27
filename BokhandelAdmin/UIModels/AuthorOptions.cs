using BokhandelAdmin.Models;

namespace BokhandelAdmin.UIModels;

public class AuthorOption
{
    public Forfattare Author { get; set; } = null!;

    public bool IsSelected { get; set; }

    public string DisplayName =>
        $"{Author.Fornamn} {Author.Efternamn}";
}