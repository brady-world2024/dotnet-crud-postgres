using CrudDemo.Dtos;

namespace CrudDemo.Services;

public interface ITodoService
{
    Task<TodoReadDto> CreateAsync(TodoCreateDto dto);
    Task<List<TodoReadDto>> GetAllAsync();
    Task<TodoReadDto?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(int id, TodoUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
