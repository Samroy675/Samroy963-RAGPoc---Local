namespace Local_RAGPoc_Demo1.RAGPoc.Core.Chunking
{
    public class TextChunker
    {
        public static List<string> Chunk(string text, int chunkSize = 600)
        {
            var chunks = new List<string>();

            for (int i = 0; i < text.Length; i += chunkSize)
            {
                chunks.Add(
                    text.Substring(i, Math.Min(chunkSize, text.Length - i))
                );
            }

            return chunks;
        }
    }
}
