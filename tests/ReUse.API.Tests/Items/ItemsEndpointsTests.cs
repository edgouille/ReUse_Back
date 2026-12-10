using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using ReUse.API.Tests.Contract;

namespace ReUse.API.Tests.Items;

/// <summary>GET /items et GET /items/{id} : chaque réponse est vérifiée contre openapi.yaml.</summary>
public class ItemsEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static OpenApiContract Contract => OpenApiContract.Instance;

    [Fact]
    public async Task List_returns_a_page_that_matches_the_contract()
    {
        var response = await _client.GetAsync("/items");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items");
        Assert.Equal(1, body.GetProperty("page").GetInt32());
        Assert.Equal(20, body.GetProperty("pageSize").GetInt32());
        Assert.True(body.GetProperty("totalItems").GetInt32() > 0);
    }

    [Fact]
    public async Task List_applies_filters_and_pagination()
    {
        var response = await _client.GetAsync("/items?mode=loan&available=true&pageSize=1&page=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items");
        var data = body.GetProperty("data");
        Assert.Equal(1, data.GetArrayLength());
        Assert.Equal("loan", data[0].GetProperty("mode").GetString());
        Assert.Equal(2, body.GetProperty("totalItems").GetInt32());
    }

    [Theory]
    [InlineData("/items?pageSize=500", "pageSize")]
    [InlineData("/items?page=0", "page")]
    [InlineData("/items?mode=vente", "mode")]
    [InlineData("/items?available=peut-etre", "available")]
    public async Task List_rejects_invalid_parameters_with_422(string url, string field)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items");
        Assert.Equal("/problems/validation-error", body.GetProperty("type").GetString());
        Assert.True(body.GetProperty("errors").TryGetProperty(field, out _), $"errors devrait citer {field}");
    }

    [Fact]
    public async Task Get_returns_the_item()
    {
        var response = await _client.GetAsync("/items/301");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items/{id}");
        Assert.Equal(301, body.GetProperty("id").GetInt64());
        Assert.Equal("donation", body.GetProperty("mode").GetString());
    }

    [Fact]
    public async Task Get_unknown_item_returns_404_problem()
    {
        var response = await _client.GetAsync("/items/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items/{id}");
        Assert.Equal("/problems/not-found", body.GetProperty("type").GetString());
        Assert.Equal("/items/999", body.GetProperty("instance").GetString());
    }

    [Theory]
    [InlineData("/items/abc")]
    [InlineData("/items/0")]
    public async Task Get_with_invalid_id_returns_422_problem(string url)
    {
        var response = await _client.GetAsync(url);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await Contract.AssertConformsAsync(response, "GET", "/items/{id}");
        Assert.True(body.GetProperty("errors").TryGetProperty("id", out _));
    }
}
