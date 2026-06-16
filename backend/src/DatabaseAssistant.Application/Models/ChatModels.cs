namespace DatabaseAssistant.Application.Models;

public record ChatRequest(string Message, Guid? ConversationId = null);

public record ChatResponse(
    Guid ConversationId,
    string Answer,
    IReadOnlyList<ToolCallSummary> ToolCalls,
    IReadOnlyList<KnowledgeSource> Sources);

public record ToolCallSummary(string ToolName, string InputSummary);

public record KnowledgeSource(string Document, string Excerpt);

public record CustomerSummary(
    Guid Id,
    string Name,
    string Country,
    string Status,
    DateTimeOffset CreatedAt,
    decimal? TotalPurchaseAmount = null);

public record CustomerSearchResult(
    int TotalCount,
    int Page,
    int PageSize,
    bool HasNextPage,
    IReadOnlyList<CustomerSummary> Customers,
    string? Warning = null);

public record OrderSummary(
    Guid Id,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    DateTimeOffset OrderDate);

public record OrderSearchResult(
    int TotalCount,
    int Page,
    int PageSize,
    bool HasNextPage,
    IReadOnlyList<OrderSummary> Orders,
    string? Warning = null);

public record AggregationGroup(string Key, int Count, decimal? Sum = null);

public record AggregationResult(
    string GroupByField,
    IReadOnlyList<AggregationGroup> Groups);

public record ConversationHistoryResponse(
    Guid ConversationId,
    IReadOnlyList<HistoryMessage> Messages);

public record HistoryMessage(string Role, string Content, DateTimeOffset Timestamp);
