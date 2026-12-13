using ePointmentServer.Application.Features.Auth.Login;
using ePointmentServer.WepApı.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ePointmentServer.WepApı.Controllers;

                                       //bu abstraction sınıfını oluşturarak controller larda sürekli tekrar eden şeyleri bir yere toplamış olduk ve yeni controller oluşturduğumuz da yine bu kısmı kalıtım olarak vericez 
public sealed  class AuthController : ApiController
{
    public AuthController(IMediator mediator) : base(mediator)
    {
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginCommand request ,CancellationToken cancellationToken)
    {
        var response =await _mediator.Send(request , cancellationToken);
        return StatusCode(response.StatusCode, response);
    }


}
