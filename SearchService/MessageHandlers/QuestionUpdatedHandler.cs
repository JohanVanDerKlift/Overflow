using System.Text.RegularExpressions;
using Contract;
using Typesense;

namespace SearchService.MessageHandlers;

public class QuestionUpdatedHandler
{
    public async Task HandleAsync(QuestionUpdated message, ITypesenseClient client)
    {
        await client.UpdateDocument("questions", message.QuestionId, new
        {
            message.Title,
            Content = StripHtml(message.Content),
            Tags = message.Tags.ToArray()
        });
    }
    
    private static string StripHtml(string content)
    {
        return Regex.Replace(content, "<.*?>", string.Empty);
    }
}