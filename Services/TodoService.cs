using CrudDemo.Data;
using CrudDemo.Dtos;
using CrudDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudDemo.Services;

public class TodoService : ITodoService
{
    private readonly AppDbContext _db;

    public TodoService(AppDbContext db) => _db = db;

    public async Task<TodoReadDto> CreateAsync(TodoCreateDto dto)
    {
        var entity = new TodoItem
        {
            Title = dto.Title.Trim(),
            IsDone = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.TodoItems.Add(entity);
        await _db.SaveChangesAsync();

        return ToReadDto(entity);
    }

    public async Task<List<TodoReadDto>> GetAllAsync()
    {
        return await _db.TodoItems
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TodoReadDto
            {
                Id = x.Id,
                Title = x.Title,
                IsDone = x.IsDone,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<TodoReadDto?> GetByIdAsync(int id)
    {
        var entity = await _db.TodoItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return entity == null ? null : ToReadDto(entity);
    }

    public async Task<bool> UpdateAsync(int id, TodoUpdateDto dto)
    {
        var entity = await _db.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        entity.Title = dto.Title.Trim();
        entity.IsDone = dto.IsDone;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _db.TodoItems.FirstOrDefaultAsync(x => x.Id == id);
        if (entity == null) return false;

        _db.TodoItems.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    private static TodoReadDto ToReadDto(TodoItem x) => new()
    {
        Id = x.Id,
        Title = x.Title,
        IsDone = x.IsDone,
        CreatedAt = x.CreatedAt
    };
}
