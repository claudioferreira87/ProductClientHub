using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products;

public class DeleteProductUseCase
{
  public void Execute(Guid id)
  {
    var dbContext = new ProductClientHubDbContext();
    var product = dbContext.Products.FirstOrDefault(product => product.Id == id);

    if (product is null)
      throw new NotFoundException("Product not found");

    dbContext.Products.Remove(product);
    dbContext.SaveChanges();
  }
}