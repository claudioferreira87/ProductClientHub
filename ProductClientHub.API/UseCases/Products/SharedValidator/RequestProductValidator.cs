using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCases.Products.SharedValidator;

public class RequestProductValidator: AbstractValidator<RequestProductJson>
{
  public RequestProductValidator()
  {
    RuleFor(product => product.Name).NotEmpty().WithMessage("Product name is not valid");
    RuleFor(product => product.Brand).NotEmpty().WithMessage("Product brand is not valid");
    RuleFor(product => product.Price).GreaterThan(0).WithMessage("Product price is not valid");
    
  }
}