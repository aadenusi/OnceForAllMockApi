using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using OnceForAllMockApi.Api.Models;
using Reqnroll;

namespace OnceForAllMockApi.Tests.Steps;

[Binding]
public sealed class ContractorEndpointSteps : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private HttpClient? _client;
    private HttpResponseMessage? _response;
    private ContractorResponse? _contractor;
    private string _contractorId = string.Empty;

    [Given("the contractor id is \"(.*)\"")]
    public void GivenTheContractorIdIs(string contractorId)
    {
        _contractorId = contractorId;
        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "123");
    }

    [When("I send the contractor GET request")]
    public async Task WhenISendTheContractorGetRequest()
    {
        _response = await GetClient().GetAsync($"/api/contractors/{_contractorId}");
    }

    [Then("the response status code should be (.*)")]
    public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        Assert.That(_response, Is.Not.Null);
        Assert.That((int)_response!.StatusCode, Is.EqualTo(expectedStatusCode));
    }

    [Then("the contractor payload should contain:")]
    public async Task ThenTheContractorPayloadShouldContain(Table table)
    {
        Assert.That(_response, Is.Not.Null);
        _contractor = await DeserializeResponseAsync(_response!);

        Assert.Multiple(() =>
        {
            foreach (var row in table.Rows)
            {
                var field = row["field"];
                var expectedValue = row["value"];
                var actualValue = field switch
                {
                    "id" => _contractor.Id,
                    "project_id" => _contractor.ProjectId,
                    "parent_contractor_id" => _contractor.ParentContractorId,
                    "company_tax_id" => _contractor.CompanyTaxId,
                    "started_at" => _contractor.StartedAt,
                    "finished_at" => _contractor.FinishedAt,
                    _ => throw new AssertionException($"Unexpected field '{field}'.")
                };

                Assert.That(actualValue, Is.EqualTo(expectedValue), $"Unexpected value for '{field}'.");
            }
        });
    }

    public void Dispose()
    {
        _response?.Dispose();
        _client?.Dispose();
        _factory.Dispose();
    }

    private HttpClient GetClient()
    {
        return _client ?? throw new AssertionException("The HTTP client was not initialized.");
    }

    private static async Task<ContractorResponse> DeserializeResponseAsync(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        var mediaType = response.Content.Headers.ContentType?.MediaType;

        if (string.Equals(mediaType, "application/xml", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(mediaType, "text/xml", StringComparison.OrdinalIgnoreCase))
        {
            var serializer = new XmlSerializer(typeof(ContractorResponse));
            using var reader = new StringReader(content);
            return (ContractorResponse)(serializer.Deserialize(reader)
                ?? throw new AssertionException("The XML response body could not be deserialized."));
        }

        return JsonSerializer.Deserialize<ContractorResponse>(content)
            ?? throw new AssertionException("The JSON response body could not be deserialized.");
    }
}
