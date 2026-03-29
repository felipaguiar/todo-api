using TodoApi.Domain.Enums;

namespace TodoApi.Domain.Entities
{
    public class TodoItem
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly ExpirationDate { get; set; }
        public TodoStatus Status { get; set; }
    }
}
