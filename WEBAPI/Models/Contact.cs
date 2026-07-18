using System.Text.Json.Serialization;

public class Contact
{
    [JsonIgnore]
    public int id {get; set;}
    public string Name {get; set;}
    //public int PhoneNumber {get; set;}
    public string Email {get; set;}
}