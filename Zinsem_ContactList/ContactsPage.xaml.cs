using Zinsem_ContactList.Data;
using Zinsem_ContactList.Models;

namespace Zinsem_ContactList;

public partial class ContactsPage : ContentPage
{
    public ContactsPage()
    {
        InitializeComponent();
        ContactsCollection.ItemsSource = ContactData.GetGroupedContacts();
    }

    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selected = e.CurrentSelection?.FirstOrDefault() as ContactModel;
        if (selected == null) return;

        // optional: unselect so user can tap again
        if (sender is CollectionView cv) cv.SelectedItem = null;

        await Navigation.PushAsync(new ContactDetailsPage(selected));
    }
}