using Microsoft.AspNetCore.Mvc;
using OnceForAllMockApi.Models;
using OnceForAllMockApi.Services;

namespace OnceForAllMockApi.Controllers;

[ApiController]
[Route("api/contractors")]
public sealed class ContractorsController : ControllerBase
{
    private const string ExpectedAuthorizationHeader = "Bearer 123";
    private readonly ContractorMockDataService _contractorMockDataService;

    public ContractorsController(ContractorMockDataService contractorMockDataService)
    {
        _contractorMockDataService = contractorMockDataService;
    }

    [HttpGet("{id}")]
    [Produces("application/json", "application/xml")]
    [ProducesResponseType(typeof(ContractorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<ContractorResponse> GetById(string id)
    {
        if (!Request.Headers.TryGetValue("Authorization", out var authorizationHeader) ||
            authorizationHeader != ExpectedAuthorizationHeader)
        {
            return Unauthorized();
        }

        var contractor = _contractorMockDataService.GetContractor(id);
        return contractor is null ? NotFound() : Ok(contractor);
    }
}
