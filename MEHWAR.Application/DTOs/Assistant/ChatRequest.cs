namespace MEHWAR.Application.DTOs.Assistant;

public record ChatRequest(
    List<ChatMessageDto> Messages,
    Guid? ConversationId = null);