namespace DevCard_Project.Models;

public class TopSection
{
    public string Image { get; set; }
    public string Name { get; set; }
    public string Tag { get; set; }
    public string Description { get; set; }
    public string Website { get; set; }

    public TopSection(string image , string name , string tag , string description , string website)
    {
        Image = image;
        Name = name;
        Tag = tag;
        Description = description;
        Website = website;
    }
}
