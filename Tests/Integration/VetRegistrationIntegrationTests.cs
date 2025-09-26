using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using PetClinic.Data;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace PetClinic.Tests.Integration
{
    /// <summary>
    /// Integration test for Veterinarian Registration functionality
    /// </summary>
    public class VetRegistrationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public VetRegistrationIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GET_VetsNew_ReturnsSuccessAndCorrectContentType()
        {
            // Act
            var response = await _client.GetAsync("/vets/new");

            // Assert
            response.EnsureSuccessStatusCode(); // Status Code 200-299
            Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        }

        [Fact]
        public async Task GET_VetsNew_ContainsExpectedFormElements()
        {
            // Act
            var response = await _client.GetAsync("/vets/new");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.Contains("Add Veterinarian", content);
            Assert.Contains("First Name", content);
            Assert.Contains("Last Name", content);
            Assert.Contains("Specialties", content);
            Assert.Contains("form-horizontal", content);
        }

        [Fact]
        public async Task GET_VetsIndex_ReturnsSuccess()
        {
            // Act
            var response = await _client.GetAsync("/vets.html");

            // Assert
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Test that specialties are available in the database for the form
        /// </summary>
        [Fact]
        public async Task Database_ContainsSpecialties()
        {
            // Arrange
            using var scope = _factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<PetClinicContext>();

            // Act
            var specialties = await context.Specialties.ToListAsync();

            // Assert
            Assert.NotEmpty(specialties);
            Assert.Contains(specialties, s => s.Name == "radiology");
            Assert.Contains(specialties, s => s.Name == "surgery");
            Assert.Contains(specialties, s => s.Name == "dentistry");
        }
    }
}