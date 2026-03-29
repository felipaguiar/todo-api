using System.Text.Json.Serialization;

namespace TodoApi.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TodoStatus
    {
        Pendente = 0,
        EmAndamento = 1,
        Concluido = 2
    }
}
