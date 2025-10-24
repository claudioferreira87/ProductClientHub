using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Clients.SharedValidator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.Register;

public class RegisterClientUseCase
{
    public ResponseShortClientJson Execute(RequestClientJson requestClientJson)
    {
        Validate(requestClientJson);

        var dbContext = new ProductClientHubDbContext();

        var client = new Client
        {
            Name = requestClientJson.Name,
            Email = requestClientJson.Email
        };

        dbContext.Clients.Add(client);
        dbContext.SaveChanges();

        return new ResponseShortClientJson
        {
            Id = client.Id,
            Email = client.Email

        };
    }
    
    private static void Validate(RequestClientJson requestClientJson)
    {
        var validator = new RequestClientValidator();
        var result = validator.Validate(requestClientJson);

        if (result.IsValid == false)
        {
            var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errors);
        }
    }
}