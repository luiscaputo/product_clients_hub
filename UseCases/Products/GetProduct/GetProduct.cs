using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.Comunication.Responses;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.UseCases.Products.GetProduct;

public class GetProduct
{
  public ResponseShortProduct Execute(Guid productId)
  {
    if (productId == Guid.Empty)
    {
      throw new BadHttpRequestException("Invalid product id");
    }

    var dbContext = new ProductClientHubDbContext();
    var product = dbContext.Products.FirstOrDefault(product => product.Id == productId);

    if (product == null)
    {
      throw new NotFoundException("Product not found");
    }

    return new ResponseShortProduct
    {
      Id = product.Id,
      Name = product.Name,
      Price = product.Price,
      Brand = product.Brand
    };
  }
}