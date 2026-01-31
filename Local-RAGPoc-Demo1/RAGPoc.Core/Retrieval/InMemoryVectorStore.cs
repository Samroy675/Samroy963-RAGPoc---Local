using Local_RAGPoc_Demo1.RAGPoc.Core.Models;

namespace Local_RAGPoc_Demo1.RAGPoc.Core.Retrieval
{
    public class InMemoryVectorStore : IVectorStore
    {
        private readonly List<VectorDocument> _documents = new();

        public void Add(VectorDocument document)
        {
            _documents.Add(document);
        }

        public IReadOnlyList<VectorDocument> GetAll()
        {
            return _documents;
        }

        public List<VectorDocument> Search(float[] queryEmbedding, int topK = 3)
        {
            return _documents
                .Select(doc => new
                {
                    Doc = doc,
                    Score = SimilarityCalculator.CosineSimilarity(
                        queryEmbedding,
                        doc.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Doc)
                .ToList();
        }

    }
}
