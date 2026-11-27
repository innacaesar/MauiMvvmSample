namespace MauiMvvmSample.Models;

public class GuidePage
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string Image { get; set; }

    public GuidePage(
        string title,
        string description,
        string image)
    {
        Title = title;
        Description = description;
        Image = image;
    }
}