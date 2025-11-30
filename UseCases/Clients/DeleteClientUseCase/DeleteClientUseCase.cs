using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.API.UseCases.Clients.Shareds;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Clients.DeleteClientUseCase;

public class DeleteClientUseCase
{
  public static void Execute(Guid clientId)
  {
    // var isValidGuid = Guid.TryParse(clientId.ToString(), out Guid id);
    // if(!isValidGuid)
    //   throw new BadHttpRequestException("Invalid client id");
    //

    var dbContext = new ProductClientHubDbContext();
    var clientExists = dbContext.Clients.FirstOrDefault(x => x.Id == clientId);
    
    if(clientExists is null)
      throw new NotFoundException("Client not found");
    
    dbContext.Clients.Remove(clientExists);
    dbContext.SaveChanges();
  }
}