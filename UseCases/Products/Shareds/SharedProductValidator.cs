using System.Data;
using FluentValidation;
using ProductClientsHub.Comunication.Requests;

namespace ProductClientsHub.API.UseCases.Products.Shareds;

public class SharedProductValidator : AbstractValidator<ProductRequest>
{
  public SharedProductValidator()
  {
    RuleFor(product => product.Name).NotEmpty().WithMessage("Product name is required.");
    RuleFor(product => product.Price).NotEmpty().GreaterThan(0).WithMessage("Product price is required.");
    RuleFor(product => product.Brand).NotEmpty().WithMessage("Product brand is required.");
  }
}