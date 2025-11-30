using ProductClientsHub.API.Infrastructure;
using ProductClientsHub.Comunication.Responses;

namespace ProductClientsHub.API.UseCases.Products.ListAllProducts;

public class ListAllProducts
{
  public ResponseAllProducts Execute()
  {
    var dbContext = new ProductClientHubDbContext();
    var products = dbContext.Products.ToList();

    return new ResponseAllProducts
    {
      Products = products.Select(product => new ResponseShortProduct
      {
        Id = product.Id,
        Name = product.Name,
        Price = product.Price,
        Brand = product.Brand
      }).ToList()
    };
  }
}