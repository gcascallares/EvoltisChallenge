using Domain.Models;
using Evoltis.WebUI;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;

namespace EvoltisTest
{
    public class UserControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public UserControllerIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllUsers_ReturnsOk()
        {
            var response = await _client.GetAsync("/");

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = await response.Content.ReadAsStringAsync();
            var users = JsonSerializer.Deserialize<User[]>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            users.Should().NotBeNull();
        }

        [Fact]
        public async Task AddUser_ReturnsCreatedUser()
        {
            var newUser = new
            {
                Name = "Test User",
                Email = "testuser@example.com"
            };

            var content = new StringContent(JsonSerializer.Serialize(newUser), System.Text.Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/", content);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var json = await response.Content.ReadAsStringAsync();
            var user = JsonSerializer.Deserialize<User>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            user.Should().NotBeNull();
            user.Name.Should().Be("Test User");
        }
    }
}