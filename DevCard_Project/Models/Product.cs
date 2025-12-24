using System.Text.Json.Serialization;

namespace DevCard_Project.Models;

public class Product
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("fee")]
    public string Fee { get; set; }
}
