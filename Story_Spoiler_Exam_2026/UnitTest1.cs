using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;
using Story_Spoiler_Exam_2026.DTO;

namespace Story_Spoiler_Exam_2026
{
    public class Tests
    {
        private const string baseUrl = "http://144.91.123.158:100";
        private const string userName = "kris12345";
        private const string password = "kris123456";
        private static RestClient client = null;
        private static string? newlyCreatedStoryId = null;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(baseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                userName = userName,
                password = password
            });

            var loginResponse = await loginClient.ExecuteAsync(loginRequest);

            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(loginResponse.Content, Is.Not.Null.And.Not.Empty, "Authentication response data is null");

            using JsonDocument document = JsonDocument.Parse(loginResponse.Content);
            string token = document.RootElement.GetProperty("accessToken").GetString();

            Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            });

        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateNewStorySpoiler_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Test Title",
                Description = "Test Description",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), "Failed to create new story spoiler");
            Assert.That(response.Data, Is.Not.Null, "Response data is null");
            Assert.That(response.Data.StoryId, Is.Not.Null.And.Not.Empty, "StoryId was not returned in the response");
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"), "Wrong created message in response");

            newlyCreatedStoryId = response.Data.StoryId;
        }

        [Test, Order(2)]
        public async Task EditCreatedStorySpoiler_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Edit/{newlyCreatedStoryId}", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Edited Test Title",
                Description = "Edited Test Description",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to edit the story spoiler");
            Assert.That(response.Data, Is.Not.Null, "Response data is null");
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully edited"), "Wrong edited message in response");
        }

        [Test, Order(3)]
        public async Task GetAllStorySpoiler_ShouldSucceed()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to get all story spoilers");
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty, "Response content is empty");

            using JsonDocument document = JsonDocument.Parse(response.Content);
            JsonElement storySpoilers = document.RootElement;

            Assert.That(storySpoilers.ValueKind, Is.EqualTo(JsonValueKind.Array), "Response is not an array");
            Assert.That(storySpoilers.GetArrayLength(), Is.GreaterThan(0), "Story spoilers array is empty");
        }

        [Test, Order(4)]
        public async Task DeleteEditedStorySpoiler_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Delete/{newlyCreatedStoryId}", Method.Delete);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to delete the story spoiler");
            Assert.That(response.Data, Is.Not.Null, "Response data is null");
            Assert.That(response.Data.Msg, Is.EqualTo("Deleted successfully!"), "Unexpected delete response message");
        }

        [Test, Order(5)]
        public async Task CreateNewStorySpoiler_WithMissingRequiredFields_ShouldNotSucceed()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StoryDTO
            {
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Story was created with missing required fields");
        }

        [Test, Order(6)]
        public async Task EditNonExistentStorySpoiler_ShouldNotSucceed()
        {
            var request = new RestRequest("/api/Story/Edit/13543", Method.Put);
            request.AddJsonBody(new StoryDTO
            {
                Title = "Edited Test Title",
                Description = "Edited Test Description",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), "Non-existent story was edited");
            Assert.That(response.Data, Is.Not.Null, "Response data is null");
            Assert.That(response.Data.Msg, Is.EqualTo("No spoilers..."), "Unexpected response message");
        }

        [Test, Order(7)]
        public async Task DeleteNonExistentStorySpoiler_ShouldNotSucceed()
        {
            var request = new RestRequest($"/api/Story/Delete/13543", Method.Delete);

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), "Non-existent story was deleted");
            Assert.That(response.Data, Is.Not.Null, "Response data is null");
            Assert.That(response.Data.Msg, Is.EqualTo("Unable to delete this story spoiler!"), "Unexpected delete response message");
        }
    }
}
