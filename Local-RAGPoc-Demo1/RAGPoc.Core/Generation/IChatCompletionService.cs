namespace Local_RAGPoc_Demo1.RAGPoc.Core.Generation
{
    public interface IChatCompletionService
    {
        Task<string> GetAnswerAsync(string prompt);
    }
}
