
using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.Comunication.Responses;

namespace ProductClientsHub.API.UseCases.Clients.ListClients;

public class ListClientsUseCase
{
  public ResponseAllClients Execute()
  {
    var dbContext = new ProductClientHubDbContext();
    var clients = dbContext.Clients.ToList();

    return new ResponseAllClients
    {
      Clients = clients.Select(client => new ResponseShortClient
      {
        Id = client.Id,
        Name = client.Name,
        Email =  client.Email,
      }).ToList()
    };
  }
}