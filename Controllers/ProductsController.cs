using Microsoft.AspNetCore.Mvc;
using ProductClientsHub.API.UseCases.Products.Create;
using ProductClientsHub.API.UseCases.Products.DeleteProduct;
using ProductClientsHub.API.UseCases.Products.GetProduct;
using ProductClientsHub.API.UseCases.Products.GetProductByClients;
using ProductClientsHub.API.UseCases.Products.ListAllProducts;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Comunication.Responses;

namespace ProductClientsHub.API.Controllers;

[Route("api/products")]
[ApiController]
public class ProductsController: ControllerBase
{
  [HttpGet]
  [ProducesResponseType(typeof(ResponseAllProducts), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public IActionResult Index()
  {
    var useCase = new ListAllProducts();
    var response = useCase.Execute();
    
    if (response.Products.Count == 0)
      return NoContent();
    
    return Ok(response);
  }

  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(ResponseShortProduct), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public IActionResult Show([FromRoute] Guid id)
  {
    Console.WriteLine(id);
    var useCase = new GetProduct();
    var response = useCase.Execute(id);
    
    if(response.Id == Guid.Empty)
      return NotFound();
    
    return Ok(response);
  }
  
  [HttpGet("{clientId:Guid}/products")]
  [ProducesResponseType(typeof(ResponseAllProducts), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  public IActionResult GetProductsFromClient([FromRoute] Guid clientId)
  {
    var useCase = new GetProductByClientsUseCase();
    var result = useCase.Execute(clientId);
    
    if (result.Products.Count == 0)
      return BadRequest("No client products found");
    
    return Ok(result);
  }
  
  [HttpPost("{clientId:guid}")]
  [ProducesResponseType(typeof(ResponseShortProduct), StatusCodes.Status201Created)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public IActionResult Store([FromRoute] Guid clientId,  [FromBody] ProductRequest request)
  {
    var useCase = new CreateProductUseCase();
    var response = useCase.Execute(clientId, request);
    
    return Created(string.Empty, response);
  }
  
  [HttpPut]
  public IActionResult Update()
  {
    return Ok();
  }
  
  [HttpDelete("{id:guid}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  public IActionResult Destroy([FromRoute] Guid id)
  {
    var useCase = new DeleteProductUseCase();
    useCase.Execute(id);
    
    return NoContent();
  }
}