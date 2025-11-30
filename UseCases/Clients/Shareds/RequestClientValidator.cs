using FluentValidation;
using ProductClientsHub.Comunication.Requests;

namespace ProductClientsHub.API.UseCases.Clients.Shareds;

public class RequestClientValidator: AbstractValidator<ClientsRequest>
{
    public RequestClientValidator()
    {
        RuleFor(client => client.Email).NotEmpty().EmailAddress().WithMessage("Email is required");
        RuleFor(client => client.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(client => client.BirthDate).NotEmpty().WithMessage("BirthDate is required");
    }
}