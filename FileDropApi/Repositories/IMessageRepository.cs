using FileDropApi.Models;

namespace FileDropApi.Repositories
{
    public interface IMessageRepository
    {
        Task<Message> AddMessageAsync(string message);
        Task<IEnumerable<Message>> GetAllMessagesAsync();
        Task<Message?> GetMessageByIdAsync(int id);
        Task<Message?> UpdateMessageAsync(Message input);
        Task<bool> DeleteMessageAsync(int id);
    }
}
