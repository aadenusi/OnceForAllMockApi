using NUnit.Framework;
using Reqnroll;
using OnceForAllMockApi.IntegrationTests.Configuration;
using OnceForAllMockApi.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Serialization;

namespace OnceForAllMockApi.IntegrationTests.Steps;

[Binding]
public class ContractorApiStepDefinitions 
    : IDisposable
{
    private HttpClient _httpClient = null!; // HTTP client for making API requests
    private HttpResponseMessage? _response; // Stores the most recent HTTP response
    private ContractorResponse? _contractorResponse; // Deserialized contractor data from the response
    private JsonElement? _jsonResponse; // Raw JSON element for additional validation scenarios

    [BeforeScenario]
    public void Setup()
    {
        _httpClient = new HttpClient(); /// Initialize HTTP client before each test scenario.
    }

    [Given("the API is running at base URL")]
    public void GivenTheAPIIsRunningAtBaseURL()
    {
        var baseUrl = TestConfiguration.Instance.BaseUrl;
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "123");
    }

    [When(@"I request contractor with ID ""(.*)""")]
    public async Task WhenIRequestContractorWithID(string contractorId)
    {
        _response = await _httpClient.GetAsync($"/api/contractors/{contractorId}");
    }

    [Then(@"the response status code should be (.*)")]
    public async Task ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        Assert.That((int)_response!.StatusCode, Is.EqualTo(statusCode));  // Verify the HTTP status code matches expected value

        if (statusCode == 200)
        {
            var contentType = _response.Content.Headers.ContentType?.MediaType; // Extract media type from Content-Type header (e.g., "application/json")
            var content = await _response.Content.ReadAsStringAsync();

            // Check if response is XML format (handles both application/xml and text/xml)
            if (string.Equals(contentType, "application/xml", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(contentType, "text/xml", StringComparison.OrdinalIgnoreCase))
            {
                var serializer = new XmlSerializer(typeof(ContractorResponse));
                using var reader = new StringReader(content);
                _contractorResponse = serializer.Deserialize(reader) as ContractorResponse;
            }
            // Deserialize JSON response
            else
            {
                _jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
                _contractorResponse = JsonSerializer.Deserialize<ContractorResponse>(content);
            }
        }
    }

    [Then(@"the contractor field ""(.*)"" should be ""(.*)""")]
    public void ThenTheContractorFieldShouldBe(string fieldName, string expectedValue)
    {
        Assert.That(_contractorResponse, Is.Not.Null);

        var propertyValue = fieldName switch
        {
            "id" => _contractorResponse!.Id,
            "project_id" => _contractorResponse!.ProjectId,
            "parent_contractor_id" => _contractorResponse!.ParentContractorId,
            "company_tax_id" => _contractorResponse!.CompanyTaxId,
            "started_at" => _contractorResponse!.StartedAt,
            "finished_at" => _contractorResponse!.FinishedAt,
            _ => throw new ArgumentException($"Unknown field: {fieldName}")
        };

        Assert.That(propertyValue, Is.EqualTo(expectedValue));
    }


    [Then("the contractor field id should be {string}")]
    public void ThenTheContractorFieldIdShouldBe(string id)
    {
        throw new PendingStepException();
    }

    [AfterScenario]
    public void Dispose()
    {
        _httpClient?.Dispose();
        _response?.Dispose();
    }
}
