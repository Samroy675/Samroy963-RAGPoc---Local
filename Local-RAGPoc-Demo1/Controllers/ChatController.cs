using Local_RAGPoc_Demo1.RAGPoc.Core.Embeddings;
using Local_RAGPoc_Demo1.RAGPoc.Core.Generation;
using Local_RAGPoc_Demo1.RAGPoc.Core.Retrieval;
using Microsoft.AspNetCore.Mvc;

namespace Local_RAGPoc_Demo1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _store;
        private readonly IChatCompletionService _response;

        public ChatController(
            IEmbeddingService embeddingService,
            IVectorStore store,
            IChatCompletionService response)
        {
            _embeddingService = embeddingService;
            _store = store;
            _response = response;
        }

        [HttpGet]
        public async Task<IActionResult> Chat([FromQuery] string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return BadRequest("Question cannot be empty.");
            }

            // DEBUG: verify store state
            var storeCount = _store.GetAll().Count;
            Console.WriteLine($"STORE COUNT (CHAT): {storeCount}");

            // 1. Embed the question
            var queryEmbedding =
                await _embeddingService.GenerateEmbeddingAsync(question);

            // 2. Retrieve relevant chunks
            var documents = _store.Search(queryEmbedding, topK: 3);
            Console.WriteLine($"RETRIEVED DOCS: {documents.Count}");

            if (!documents.Any())
            {
                return Ok(new
                {
                    Answer = "I don't know.",
                    Reason = "No relevant context found in vector store."
                });
            }

            var context = string.Join("\n", documents.Select(d => d.Content));

            Console.WriteLine("CONTEXT PASSED TO LLM:");
            Console.WriteLine(context);

            // 3. Build augmented prompt (CLEAN FORMAT)
            var prompt = $"""
              You are an assistant that answers questions strictly using the provided context.
              If the answer is not present in the context, say "I don't know".

              Context:
              {context}

              Question:
              {question}
              """;

            // 4. Generate response
            var answer = await _response.GetAnswerAsync(prompt);

            return Ok(new
            {
                Answer = answer,
                ContextUsed = documents.Select(d => d.Content)
            });
        }
    }
}
