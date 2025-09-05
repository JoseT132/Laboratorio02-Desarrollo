using FileDropApi.Models;
using FileDropApi.Repositories;

namespace FileDropApi.Services;

public class MessageService : IMessageService
{
    private readonly IMessageRepository _repository;

    public MessageService(IMessageRepository repository)
    {
        _repository = repository;
    }

    public async Task<Message> CreateMessageAsync(string message)
    {
        return await _repository.AddMessageAsync(message);
    }

    public async Task<IEnumerable<Message>> GetAllMessagesAsync()
    {
        return await _repository.GetAllMessagesAsync();
    }

    public async Task<Message?> GetMessageByIdAsync(int id)
    {
        return await _repository.GetMessageByIdAsync(id);
    }

    public async Task<Message?> UpdateMessageAsync(Message input)
    {
        return await _repository.UpdateMessageAsync(input);
    }

    public async Task<bool> DeleteMessageAsync(int id)
    {
        return await _repository.DeleteMessageAsync(id);
    }
}
