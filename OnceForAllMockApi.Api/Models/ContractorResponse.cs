using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace OnceForAllMockApi.Api.Models;

[XmlRoot("contractor")]
public sealed class ContractorResponse
{
    [JsonPropertyName("id")]
    [XmlElement("id")]
    public required string Id { get; init; }

    [JsonPropertyName("project_id")]
    [XmlElement("project_id")]
    public required string ProjectId { get; init; }

    [JsonPropertyName("parent_contractor_id")]
    [XmlElement("parent_contractor_id")]
    public required string ParentContractorId { get; init; }

    [JsonPropertyName("company_tax_id")]
    [XmlElement("company_tax_id")]
    public required string CompanyTaxId { get; init; }

    [JsonPropertyName("started_at")]
    [XmlElement("started_at")]
    public required string StartedAt { get; init; }

    [JsonPropertyName("finished_at")]
    [XmlElement("finished_at")]
    public required string FinishedAt { get; init; }
}
