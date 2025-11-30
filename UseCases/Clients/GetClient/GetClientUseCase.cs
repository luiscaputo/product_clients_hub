using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.Comunication.Responses;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Clients.GetClient;

public class GetClientUseCase
{
  public ResponseShortClient Execute(Guid id)
  {
    var dbContext = new ProductClientHubDbContext();
    var client = dbContext.Clients.FirstOrDefault(x => x.Id == id);
    
    if(client is null)
      throw new NotFoundException("Client not found");
    
    return new  ResponseShortClient
      {
        Id = client.Id,
        Name = client.Name,
        Email = client.Email,
      };
  }
}