using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ReUse.API.Tests;

public class DocumentationTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Contract_is_served_as_is()
    {
        var response = await _client.GetAsync("/openapi.yaml");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/yaml", response.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("openapi: 3.1.0", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Docs_page_reads_the_contract()
    {
        var response = await _client.GetAsync("/docs");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("data-url=\"/openapi.yaml\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Generated_openapi_document_is_no_longer_served()
    {
        var response = await _client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
