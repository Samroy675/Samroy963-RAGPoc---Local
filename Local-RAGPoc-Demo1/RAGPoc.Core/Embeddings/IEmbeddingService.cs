namespace Local_RAGPoc_Demo1.RAGPoc.Core.Embeddings
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(string text);
    }
}
