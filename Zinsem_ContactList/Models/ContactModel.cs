namespace Zinsem_ContactList.Models;

public class ContactModel
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Description { get; set; } = "";
    public string Photo { get; set; } = "";

    public string GroupKey => string.IsNullOrWhiteSpace(Name) ? "#" : Name.Substring(0, 1).ToUpper();
}