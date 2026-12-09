using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CloneEbay.Web.Controllers.Api;

/// <summary>
/// SKELETON - owner: Group 4 (payment / shipping integration).
/// The simulated payment / carrier endpoints must verify an auth token and a secured key
/// (header X-Api-Key, value from configuration) before doing anything.
/// </summary>
[ApiController]
[Route("api/payments")]
[AllowAnonymous]
public class PaymentsApiController : ControllerBase
{
    [HttpPost("simulate")]
    [IgnoreAntiforgeryToken] // machine-to-machine call, protected by the api key instead of a CSRF token
    public IActionResult Simulate() =>
        StatusCode(StatusCodes.Status501NotImplemented, new { error = "Not implemented yet (Group 4)." });
}
