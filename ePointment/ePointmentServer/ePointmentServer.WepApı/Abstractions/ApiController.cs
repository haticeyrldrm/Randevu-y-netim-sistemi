using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ePointmentServer.WepApı.Abstractions
{

    [Route("Api/[controller]/[action]")]
    [ApiController]
    public abstract class ApiController :ControllerBase
    {
        public readonly IMediator _mediator;

        protected ApiController(IMediator mediator)

        {
            _mediator = mediator;
        }

    }
}
