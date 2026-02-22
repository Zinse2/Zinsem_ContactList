using System.Collections.ObjectModel;
using System.Linq;
using Zinsem_ContactList.Models;

namespace Zinsem_ContactList.Data;

public static class ContactData
{
    public static ObservableCollection<ContactGroup> GetGroupedContacts()
    {
       
        var contacts = new List<ContactModel>
        {
           new() { Name="Aaron Miles",  Email="aaron.miles@example.com",  Phone="(513) 555-0101", Description="IT student who likes mobile UI design.",        Photo="pic1.png" },
           new() { Name="Alyssa Chen",  Email="alyssa.chen@example.com",  Phone="(513) 555-0102", Description="Enjoys app testing and debugging.",            Photo="pic2.png" },
           new() { Name="Andre Lewis",  Email="andre.lewis@example.com",  Phone="(513) 555-0103", Description="Interested in security and networking.",       Photo="pic3.png" },

           new() { Name="Brianna Stone",Email="brianna.stone@example.com",Phone="(513) 555-0104", Description="Likes clean UI and accessibility.",            Photo="pic4.png" },
           new() { Name="Brandon Reed", Email="brandon.reed@example.com", Phone="(513) 555-0105", Description="Works on backend APIs and data models.",       Photo="pic1.png" },
           new() { Name="Bella Ortiz",  Email="bella.ortiz@example.com",  Phone="(513) 555-0106", Description="Enjoys cross-platform development.",          Photo="pic2.png" },

           new() { Name="Caleb Wright", Email="caleb.wright@example.com", Phone="(513) 555-0107", Description="Focuses on performance and responsiveness.",   Photo="pic3.png" },
           new() { Name="Carmen Patel", Email="carmen.patel@example.com", Phone="(513) 555-0108", Description="Likes design patterns and MVVM basics.",       Photo="pic4.png" },
           new() { Name="Chris Nolan",  Email="chris.nolan@example.com",  Phone="(513) 555-0109", Description="Enjoys building mobile prototypes.",          Photo="pic1.png" },

           new() { Name="Daisy Nguyen", Email="daisy.nguyen@example.com", Phone="(513) 555-0110", Description="Enjoys UI polish and animations.",            Photo="pic2.png" },
           new() { Name="Derek Price",  Email="derek.price@example.com",  Phone="(513) 555-0111", Description="Interested in device features and sensors.",   Photo="pic3.png" },
           new() { Name="Daniel Brooks",Email="daniel.brooks@example.com",Phone="(513) 555-0112", Description="Likes writing clear documentation.",           Photo="pic1.png" },

           new() { Name="Ethan Zins",   Email="ethan.zins@example.com",   Phone="(513) 555-0113", Description="IT/Cybersecurity student building MAUI apps.", Photo="pic1.png" },
           new() { Name="Elena Hart",   Email="elena.hart@example.com",   Phone="(513) 555-0114", Description="Enjoys UX and usability testing.",            Photo="pic2.png" },
           new() { Name="Evan Kim",     Email="evan.kim@example.com",     Phone="(513) 555-0115", Description="Interested in mobile security basics.",       Photo="pic3.png" },
};

        // Group alphabetically by first letter
        var grouped = contacts
            .OrderBy(c => c.Name)
            .GroupBy(c => c.GroupKey)
            .Select(g => new ContactGroup(g.Key, g))
            .ToList();

        return new ObservableCollection<ContactGroup>(grouped);
    }
}