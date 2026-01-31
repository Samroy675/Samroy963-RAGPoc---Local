namespace Local_RAGPoc_Demo1.RAGPoc.Core.Models
{
    public class VectorDocument
    {
        public string Content { get; set; } = string.Empty;
        public float[] Embedding { get; set; } = Array.Empty<float>();
    }
}
