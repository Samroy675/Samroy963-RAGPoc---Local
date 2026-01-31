using System.Text.Json;

namespace Local_RAGPoc_Demo1.RAGPoc.Core.Generation
{
    public class OllamaChatCompletionService : IChatCompletionService
    {
        private readonly HttpClient _httpClient;
        public OllamaChatCompletionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetAnswerAsync(string prompt)
        {
            var request = new
            {
              model = "llama3",
              prompt = prompt,
              stream = false
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", request);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);

            return json
                .RootElement
                .GetProperty("response")
                .GetString() ?? string.Empty;
        }
    }
}
