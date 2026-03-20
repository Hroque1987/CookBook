using Microsoft.AspNetCore.Mvc;
using MyrecipyBook.Comunication.Requests;
using MyrecipyBook.Comunication.Responses;


namespace MyRecipyBook.API.Controllers;

[Route("[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredUserJson), StatusCodes.Status201Created)]
    public IActionResult Register(RequestRegisterUserJson request)
    {
        return Created();
    }
}
