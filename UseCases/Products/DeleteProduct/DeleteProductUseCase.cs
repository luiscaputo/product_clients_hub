using ProductClientsHub.API.Infrastructure;

namespace ProductClientsHub.API.UseCases.Products.DeleteProduct;

public class DeleteProductUseCase
{
  public void Execute(Guid productId)
  {
    var dbContext = new ProductClientHubDbContext();
    
    var product = dbContext.Products.FirstOrDefault(product => product.Id == productId);
    
    if (product is null)
      throw new BadHttpRequestException("Product not found");
    
    dbContext.Products.Remove(product);
    dbContext.SaveChanges();
  }
}