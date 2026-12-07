using System.Collections.Generic;
using System.Net;
using Foody.API.Tests.DTOs;
using Foody.API.Tests.Utilities;
using NUnit.Framework;
using RestSharp;

namespace Foody.API.Tests
{
    public class Tests
    {
        private static string foodId = null!;
        [OneTimeSetUp]
        public async Task Setup()
        {
            await BaseSetup.InitializeAsync(
                Environment.GetEnvironmentVariable("FOODY_USERNAME")!,
                Environment.GetEnvironmentVariable("FOODY_PASSWORD")!);
        }
        [Test]
        public void Login_ShouldReturnAuthenticatedClient()
        {
            Assert.That(BaseSetup.Client, Is.Not.Null);
        }
        [Test, Order(1)]
        public async Task CreateFood_ShouldReturnCreated()
        {
            var request = new RestRequest("Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Name = "Test Food",
                Description = "Food created for API testing",
                Url = ""
            });
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data?.FoodId, Is.Not.Null.And.Not.Empty);
            foodId = response.Data!.FoodId!;
            TestContext.WriteLine($"Created Food ID: {foodId}");
        }
        [Test, Order(2)]
        public async Task EditFood_ShouldReturnSuccess()
        {
            var request = new RestRequest($"Food/Edit/{foodId}", Method.Patch);
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Updated Test Food"
                }
            });
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Does.Contain("Successfully edited"));
        }
        [Test, Order(3)]
        public async Task GetAllFoods_ShouldReturnSuccess()
        {
            var request = new RestRequest("Food/All", Method.Get);
            var response = await BaseSetup.Client.ExecuteAsync<List<FoodDTO>>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);

        }
        [Test, Order(4)]
        public async Task DeleteFood_ShouldReturnSuccess()
        {
            var request = new RestRequest($"Food/Delete/{foodId}", Method.Delete);
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));

        }
        [Test, Order(5)]
        public async Task CreateFood_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("Food/Create", Method.Post);
            request.AddJsonBody(new FoodDTO
            {
                Name = "",
                Description = "",
                Url = ""
            });
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data?.FoodId, Is.Null);

        }
        [Test, Order(6)]
        public async Task EditNonExistingFood_ShouldReturnNotFound()
        {
            var request = new RestRequest($"Food/Edit/{Guid.Empty}", Method.Patch);
            request.AddJsonBody(new[]
            {
                new
                {
                    path = "/name",
                    op = "replace",
                    value = "Updated Test Food"
                }
            });
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data?.Msg, Does.Contain("No food revues"));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingFood_ShouldReturnBadRequest()
        {
            var request = new RestRequest($"Food/Delete/{foodId}", Method.Delete);
            var response = await BaseSetup.Client.ExecuteAsync<ApiResponseDTO>(request);
            TestContext.WriteLine($"Status: {response.StatusCode}; Content: {response.Content}");
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data?.Msg, Does.Contain("Unable to delete this food revu"));
        }
    }
}
