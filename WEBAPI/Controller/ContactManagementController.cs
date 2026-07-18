using Microsoft.AspNetCore.Mvc;

public class ContactManagementController : ControllerBase
{
    private readonly IStorage storage;
    public ContactManagementController(IStorage storage)
    {
        this.storage = storage;
    }
    [HttpPost("contact")]
    public IActionResult Create([FromBody] Contact contact)
    {
        bool res = storage.Add(contact);
        if (res)
        {
            return Ok(contact);
        }    
        return Conflict("контакт с указаным id существует");
    }
    [HttpGet("contact")]
    public ActionResult<List<Contact>> GetContact()
    {
        return Ok(storage.GetContacts());
    }
    [HttpDelete("contact/{Id}")]
    public IActionResult DeleteContact([FromRoute] int Id)
    {
        
        bool res = storage.Remove(Id);
        if (res) return NoContent();
        return BadRequest("ошибка id");
    }

        [HttpPut("contact/{Id}")]
    public IActionResult UpdateContact([FromBody] ContactDTO contactDto,[FromRoute]int Id)
    {
        bool res = storage.UpdateContact(contactDto,Id);
        if(res) return Ok();
        return Conflict("ошибка обновления");
    }
}