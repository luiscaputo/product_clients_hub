using Microsoft.EntityFrameworkCore;
using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.Comunication.Responses;

namespace ProductClientsHub.API.UseCases.Products.GetProductByClients;

public class GetProductByClientsUseCase
{
  public ResponseShortClient Execute(Guid clientId)
  {
    if (clientId == Guid.Empty)
      throw new BadHttpRequestException("ClientId cannot be empty");

    var dbContext = new ProductClientHubDbContext();
    var products = dbContext.Clients
      .Include(client => client.Products)
      .FirstOrDefault(client => client.Id == clientId);
    
    if(products is null)
      throw new BadHttpRequestException("Client products not found");

    return new ResponseShortClient()
    {
      Id = products.Id,
      Name = products.Name,
      Email = products.Email,
      Products = products.Products.Select(product => new ResponseShortProduct
      {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price,
        Brand = product.Brand,
      }).ToList()
    };
  }
}