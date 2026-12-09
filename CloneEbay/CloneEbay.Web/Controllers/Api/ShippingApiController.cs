using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers.Api;

/// <summary>SKELETON - owner: Group 4. Simulated carrier callbacks (tracking number, delivery status).</summary>
[ApiController]
[Route("api/shipping")]
[AllowAnonymous]
public class ShippingApiController : ControllerBase
{
    [HttpPost("status")]
    [IgnoreAntiforgeryToken]
    public IActionResult UpdateStatus() =>
        StatusCode(StatusCodes.Status501NotImplemented, new { error = "Not implemented yet (Group 4)." });
}
