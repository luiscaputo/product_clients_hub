using ProductClientsHub.API.Entities;
using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.API.UseCases.Clients.Shareds;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Comunication.Responses;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Clients.Register;

public class RegisterClientUseCase
{
  public ResponseShortClient Execute(ClientsRequest input)
  {
    Validate(input);   

    var dbContext = new ProductClientHubDbContext();
    
    var entity = new Client
    {
      Name = input.Name,
      Email = input.Email,
      Age = DateTime.Now.Year-input.BirthDate.Year,
    };

    dbContext.Clients.Add(entity);
    dbContext.SaveChanges();
      
    return new ResponseShortClient
    {
      Id = entity.Id,
      Name = entity.Name,
      Email = entity.Email,
    };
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