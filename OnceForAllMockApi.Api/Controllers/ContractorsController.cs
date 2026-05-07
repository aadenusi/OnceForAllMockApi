using Microsoft.AspNetCore.Mvc;
using OnceForAllMockApi.Api.Models;

namespace OnceForAllMockApi.Api.Controllers;

[ApiController]
[Route("api/contractors")]
public sealed class ContractorsController : ControllerBase
{
    private const string ExpectedAuthorizationHeader = "Bearer 123";

    private static readonly ContractorResponse Contractor = new()
    {
        Id = "01H3KVBK79F0B8FYD2YV85BHVF",
        ProjectId = "01HA7B8F4SW8BMRD1RKZF6WNRV",
        ParentContractorId = "01H3KVBK79F0B8FYD2YV85BDDD",
        CompanyTaxId = "04339985T",
        StartedAt = "2001-01-01",
        FinishedAt = "2001-02-13"
    };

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

        if (!string.Equals(id, Contractor.Id, StringComparison.Ordinal))
        {
            return NotFound();
        }

        return Ok(Contractor);
    }
}
