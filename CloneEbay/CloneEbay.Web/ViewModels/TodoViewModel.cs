namespace CloneEbay.Web.ViewModels;

/// <summary>Used by the placeholder page of features that are not implemented yet.</summary>
public class TodoViewModel
{
    public string Title { get; set; } = "";
    public string Owner { get; set; } = "";
    public List<string> Requirements { get; set; } = new();
    public List<string> Hints { get; set; } = new();
}
