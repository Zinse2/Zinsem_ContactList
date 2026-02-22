using Zinsem_ContactList.Models;

namespace Zinsem_ContactList;

public partial class ContactDetailsPage : ContentPage
{
    private readonly ContactModel _contact;

    public ContactDetailsPage(ContactModel contact)
    {
        InitializeComponent();
        _contact = contact;

        PhotoImage.Source = _contact.Photo;
        NameLabel.Text = _contact.Name;
        EmailLabel.Text = $"Email: {_contact.Email}";
        PhoneLabel.Text = $"Phone: {_contact.Phone}";
        DescriptionLabel.Text = $"Description: {_contact.Description}";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}