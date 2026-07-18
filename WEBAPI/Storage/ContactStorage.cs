
public class InMemoryStorage : IStorage
{
    private List<Contact> Contacts {get; set;}
    public InMemoryStorage()
    {
        this.Contacts = new List<Contact>();
        for(int i = 0; i <= 5; i++)
        {
            this.Contacts.Add(new Contact(){
                id = i,
                Name = $"Name {i}",
                Email = $"{Guid.NewGuid().ToString().Substring(0,5)}@mail.ru"
            });
        }
    }
    public List<Contact> GetContacts()
    {
        return this.Contacts;
    }

    public bool Add(Contact contact)
    {
        foreach(var item in Contacts)
        {
            if(contact.id == item.id)
            {
                return false;
            }
        }
        Contacts.Add(contact);
        return true;
    }
    public bool Remove(int id)
    {
                for(int i=0;i< this.Contacts.Count; i++)
        {
            if(this.Contacts[i].id == id){
            this.Contacts.Remove(this.Contacts[i]);
            return true;
            }
        }
        return false;
    }
    public bool UpdateContact(ContactDTO contactDto,int Id)
    {
                Contact contact;
        for(int i=0;i< this.Contacts.Count; i++)
        {
            if(this.Contacts[i].id == Id){
            contact = this.Contacts[i];
            contact.Email = contactDto.Email;
            contact.Name = contactDto.Name;
            return true;
            }
        }
        return false;
    }
} 