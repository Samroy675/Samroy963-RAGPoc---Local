using Local_RAGPoc_Demo1.RAGPoc.Core.Chunking;
using Local_RAGPoc_Demo1.RAGPoc.Core.Embeddings;
using Local_RAGPoc_Demo1.RAGPoc.Core.Models;
using Local_RAGPoc_Demo1.RAGPoc.Core.Retrieval;
using Microsoft.AspNetCore.Mvc;

namespace Local_RAGPoc_Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeedController : ControllerBase
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IWebHostEnvironment _env;
        public readonly IVectorStore _store;

        public SeedController(
            IEmbeddingService embeddingService,
            IWebHostEnvironment env,
            IVectorStore store)
        {
            _embeddingService = embeddingService;
            _env = env;
            _store = store;
        }


        [HttpPost]
        public async Task<IActionResult> Seed()
        {
            var filePath = Path.Combine(
                _env.ContentRootPath,
                "data",
                "company-policies.txt"
            );

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound($"File not found at path: {filePath}");
            }

            var text = System.IO.File.ReadAllText(filePath);

            var chunks = TextChunker.Chunk(text);

            foreach (var chunk in chunks)
            {
                var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk);

                _store.Add(new VectorDocument
                {
                    Content = chunk,
                    Embedding = embedding
                });
            }

            return Ok(new
            {
                ChunksStored = chunks.Count
            });
        }
    }
}
