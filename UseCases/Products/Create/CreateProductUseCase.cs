using ProductClientsHub.API.Entities;
using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.API.UseCases.Products.Shareds;
using ProductClientsHub.Comunication.Requests;
using ProductClientsHub.Comunication.Responses;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Products.Create;

public class CreateProductUseCase
{
  public ResponseShortProduct Execute(Guid clientId, ProductRequest request)
  {
    var dbContext = new ProductClientHubDbContext();

    Validate(dbContext, clientId, request);

    var entity = new Product
    {
      Brand = request.Brand,
      Name = request.Name,
      ClientId = clientId,
      Price = request.Price,
    };
    
    dbContext.Products.Add(entity);
    dbContext.SaveChanges();

    return new ResponseShortProduct
    {
      Id = entity.Id,
      Name = entity.Name,
      Brand = entity.Brand,
      Price = entity.Price,
    };
  }

  private static void Validate(ProductClientHubDbContext dbContext, Guid clientId, ProductRequest request)
  {
    var clientExists = dbContext.Clients.Any(client => client.Id == clientId);
    if (clientExists == false)
      throw new NotFoundException("Client not found");
   
    var validatorProduct = new SharedProductValidator();

    var result = validatorProduct.Validate(request);
    
    if (result.IsValid) return;
    var errors = result.Errors.Select(error => error.ErrorMessage).ToList();
    throw new ErrorOnValidationException(errors);
  }
}