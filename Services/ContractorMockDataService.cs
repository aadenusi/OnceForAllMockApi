using OnceForAllMockApi.Models;

namespace OnceForAllMockApi.Services;

public sealed class ContractorMockDataService
{
    private static readonly List<ContractorResponse> Contractors =
    [
        new()
        {
            Id = "01H3KVBK79F0B8FYD2YV85BHVF",
            ProjectId = "01HA7B8F4SW8BMRD1RKZF6WNRV",
            ParentContractorId = "01H3KVBK79F0B8FYD2YV85BDDD",
            CompanyTaxId = "04339985T",
            StartedAt = "2001-01-01",
            FinishedAt = "2001-02-13"
        },
        new()
        {
            Id = "02H3KVBK79F0B8FYD2YV85RFCD",
            ProjectId = "02HA7B8F4SW8BMRD1RKZF6RXRT",
            ParentContractorId = "01H3KVBK79F0B8FYD2YV85BDDD",
            CompanyTaxId = "04339985D",
            StartedAt = "2001-01-01",
            FinishedAt = "2001-02-14"
        }
    ];

    public ContractorResponse? GetContractor(string id)
    {
        return Contractors.FirstOrDefault(c => string.Equals(c.Id, id, StringComparison.Ordinal));
    }
}
