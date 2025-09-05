using FileDropApi.Data;
using FileDropApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FileDropApi.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _db;

        public MessageRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Message> AddMessageAsync(string message)
        {
            var entity = new Message
            {
                MessageText = message,
                CreatedAt = DateTime.UtcNow
            };

            _db.Messages.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Message>> GetAllMessagesAsync()
        {
            return await _db.Messages
                .OrderByDescending(m => m.Id)
                .ToListAsync();
        }

        public Task<Message?> GetMessageByIdAsync(int id)
        {
            return _db.Messages.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Message?> UpdateMessageAsync(Message input)
        {
            var entity = await _db.Messages.FirstOrDefaultAsync(m => m.Id == input.Id);
            if (entity is null) return null;

            entity.MessageText = input.MessageText;
            entity.UpdatedAt   = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteMessageAsync(int id)
        {
            var entity = await _db.Messages.FirstOrDefaultAsync(m => m.Id == id);
            if (entity is null) return false;

            _db.Messages.Remove(entity);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
