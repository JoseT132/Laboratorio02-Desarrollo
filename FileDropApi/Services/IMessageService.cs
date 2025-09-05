using FileDropApi.Models;

namespace FileDropApi.Services;

public interface IMessageService
{
    Task<Message> CreateMessageAsync(string message);
    Task<IEnumerable<Message>> GetAllMessagesAsync();
    Task<Message?> GetMessageByIdAsync(int id);
    Task<Message?> UpdateMessageAsync(Message input);
    Task<bool> DeleteMessageAsync(int id);
}
