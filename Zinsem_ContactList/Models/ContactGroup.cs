using System.Collections.ObjectModel;

namespace Zinsem_ContactList.Models;

public class ContactGroup : ObservableCollection<ContactModel>
{
    public string Key { get; }

    public ContactGroup(string key, IEnumerable<ContactModel> contacts) : base(contacts)
    {
        Key = key;
    }
}