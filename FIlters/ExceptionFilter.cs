using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProductClientsHub.Comunication.Responses;
using ProductClientsHub.Exceptions.ExceptionBase;

namespace ProductClientsHub.API.FIlters;

public class ExceptionFilter : IExceptionFilter
{
  public void OnException(ExceptionContext context)
  {
    if (context.Exception is ProductClientsHubException productClientsHubException)
    {
      context.HttpContext.Response.StatusCode = (int)productClientsHubException.GetStatusCode();
      context.Result = new ObjectResult(new ErrorsMessage(productClientsHubException.GetErrors()));
    }
    else
    {
      ThrowUnknowError(context);
    }
  }

  private void ThrowUnknowError(ExceptionContext context)
  {
    context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Result = new ObjectResult(new ErrorsMessage(context.Exception.Message));
  }
}