using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.API.UseCases.Clients.Shareds;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Clients.Update;

public class UpdateClientUseCase
{
  public void Execute(Guid clientId, ClientsRequest input)
  {
    Validate(input);
    
    var dbContext = new ProductClientHubDbContext();
    
    var client = dbContext.Clients.FirstOrDefault(client => client.Id == clientId);

    if (client is null)
      throw new NotFoundException("Client not found");
    
    client.Name = input.Name;
    client.Email = input.Email;
    
    dbContext.Clients.Update(client);
    dbContext.SaveChanges();
  }
  private static void Validate(ClientsRequest input)
  {
    var validate = new RequestClientValidator();
    var result = validate.Validate(input);

    if (result.IsValid) return;
    var errors = result.Errors.Select(error => error.ErrorMessage).ToList();
    throw new ErrorOnValidationException(errors);
  }
  
}