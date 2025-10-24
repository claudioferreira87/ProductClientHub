using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Products;
using ProductClientHub.API.UseCases.Products.GetAll;
using ProductClientHub.API.UseCases.Products.Register;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : Controller
{
  [HttpPost] 
  [Route("{clientId}")]
  [ProducesResponseType(typeof(ResponseShortProductJson), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
  [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status400BadRequest)]
  public IActionResult Register([FromRoute] Guid clientId, [FromBody] RequestProductJson requestProductJson)
  {
    var useCase = new RegisterProductUseCase();
    var response = useCase.Execute(clientId,requestProductJson);
    return Created(string.Empty, response);
  }

  [HttpDelete]
  [Route("{id}")]
  [ProducesResponseType(typeof(ResponseShortProductJson), StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ResponseErrorMessagesJson), StatusCodes.Status404NotFound)]
  public IActionResult Delete([FromRoute] Guid id)
  {
    var useCase = new DeleteProductUseCase();
    useCase.Execute(id);

    return NoContent();
  }
  
  [HttpGet]
  [ProducesResponseType(typeof(ResponseShortProductJson), StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  public IActionResult GetAll()
  {
    var useCase =  new GetAllProductsUseCase();
    var response = useCase.Execute();

    if (response.Products.Count == 0)
      return NoContent();
       
    return Ok(response);
  }
}