using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Products.SharedValidator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Register;

public class RegisterProductUseCase
{
    private readonly ProductClientHubDbContext _dbContext = new();
  public ResponseShortProductJson Execute(Guid clientId, RequestProductJson request)
  {
    Validate(_dbContext,clientId,request);
    
    var product = new Product
    {
      Name = request.Name,
      Brand = request.Brand,
      Price = request.Price,
      ClientId = clientId
    };

    _dbContext.Products.Add(product);

    _dbContext.SaveChanges();

    return new ResponseShortProductJson
    {
      Id = product.Id,
      Name = product.Name
    };
  }

  private void Validate(ProductClientHubDbContext dbContext ,Guid clientId, RequestProductJson request)
  {

    var clientExist = dbContext.Clients.Any(client => client.Id == clientId);
    if (clientExist == false)
      throw new NotFoundException("Client not found");
    
    var validator = new RequestProductValidator();

    var result = validator.Validate(request);

    if (result.IsValid == false)
    {
      var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
      throw new ErrorOnValidationException(errors);
    }
  }
}