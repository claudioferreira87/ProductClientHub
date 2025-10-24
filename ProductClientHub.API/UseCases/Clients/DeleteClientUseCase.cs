using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients;

public class DeleteClientUseCase
{
  public void Execute(Guid id)
  {
    var dbContext = new ProductClientHubDbContext();
    var client = dbContext.Clients.FirstOrDefault(client => client.Id == id);

    if (client is null)
      throw new NotFoundException("Client not found");

    dbContext.Clients.Remove(client);
    dbContext.SaveChanges();
  }
}