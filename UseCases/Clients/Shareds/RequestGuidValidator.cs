// using FluentValidation;
// using ProductClientsHub.Comunication.Requests;
//
// namespace ProductClientsHub.API.UseCases.Clients.Shareds
// {
//   public class RequestGuidValidator : AbstractValidator<Guid>
//   {
//     public RequestGuidValidator()
//     {
//       RuleFor(client => client.Id)
//         .NotEmpty()
//         .WithMessage("Guid is required");
//     }
//   }
// }