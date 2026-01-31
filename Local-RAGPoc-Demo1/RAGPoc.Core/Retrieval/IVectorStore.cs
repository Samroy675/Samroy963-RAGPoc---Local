using Local_RAGPoc_Demo1.RAGPoc.Core.Models;

namespace Local_RAGPoc_Demo1.RAGPoc.Core.Retrieval
{
    public interface IVectorStore
    {
        void Add(VectorDocument document);
        IReadOnlyList<VectorDocument> GetAll();
        List<VectorDocument> Search(float[] queryEmbedding, int topK = 3);
    }
}
