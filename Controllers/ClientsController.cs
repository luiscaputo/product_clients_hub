using Microsoft.AspNetCore.Mvc;
using ProductClientsHub.API.UseCases.Clients.DeleteClientUseCase;
using ProductClientsHub.API.UseCases.Clients.GetClient;
using ProductClientsHub.API.UseCases.Clients.ListClients;
using ProductClientsHub.API.UseCases.Clients.Register;
using ProductClientsHub.API.UseCases.Clients.Update;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Comunication.Responses;

namespace ProductClientsHub.API.Controllers;

[Route("api/clients")]
[ApiController]
public class ClientsController : ControllerBase
{
[HttpPost]
[ProducesResponseType(typeof(ResponseShortClient), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ErrorsMessage),  StatusCodes.Status400BadRequest)]
public IActionResult Register([FromBody] ClientsRequest  request)
{
    var useCase = new RegisterClientUseCase();
    var response = useCase.Execute(request);

    return Created(string.Empty, response);
}

[HttpGet]
[ProducesResponseType(typeof(ResponseAllClients), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
public IActionResult Index()
{
    var useCase = new ListClientsUseCase();
    var response = useCase.Execute();

    if (response.Clients.Count == 0)
        return NoContent();
    
    return Ok(response);
}

[HttpGet("{id}")]
[ProducesResponseType(typeof(ResponseAllClients), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public IActionResult Show([FromRoute]Guid id)
{
    var useCase = new GetClientUseCase();
    var response = useCase.Execute(id);
    
    if(response.Id == Guid.Empty)
        return NotFound();
    
    return Ok(response);
}

[HttpPut("{id}/update")]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ErrorsMessage), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ErrorsMessage), StatusCodes.Status404NotFound)]
public IActionResult Update([FromRoute]Guid id, [FromBody] ClientsRequest  request)
{
    var useCase = new UpdateClientUseCase();
    useCase.Execute(id, request);
    
    return NoContent();
}

[HttpDelete("{id}")]
[ProducesResponseType(typeof(ErrorsMessage), StatusCodes.Status404NotFound)]
public IActionResult Delete([FromRoute] Guid id)
{
    DeleteClientUseCase.Execute(id);
    
    return NoContent();
}
}