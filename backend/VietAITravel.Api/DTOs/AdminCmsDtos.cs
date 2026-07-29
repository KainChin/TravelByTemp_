using System;
using System.Collections.Generic;

namespace VietAITravel.Api.DTOs;

public record RoleDto(Guid Id, string Name, string? Description);
public record CategoryDto(Guid Id, string Name, string Slug, string Type, string? Description, DateTime CreatedAt);
public record CreateCategoryRequest(string Name, string Slug, string Type, string? Description);

public record RegionDto(Guid Id, Guid? ParentId, string Name, string Type, string Slug, DateTime CreatedAt, string? ParentName);
public record CreateRegionRequest(Guid? ParentId, string Name, string Type, string Slug);

public record TagDto(Guid Id, string Name, string Slug, DateTime CreatedAt);
public record CreateTagRequest(string Name, string Slug);

public record AdminPermissionDto(Guid Id, string Code, string Name, string? Description, DateTime CreatedAt);
public record CreatePermissionRequest(string Code, string Name, string? Description);

public record RolePermissionDto(Guid RoleId, string RoleName, List<string> PermissionCodes);
public record UpdateRolePermissionsRequest(Guid RoleId, List<string> PermissionCodes);

public record SystemSettingDto(Guid Id, string Key, string Value, string? Description, string Group, DateTime UpdatedAt);
public record UpdateSystemSettingRequest(string Value, string? Description);

public record AiConfigDto(Guid Id, string Provider, string ModelName, double Temperature, double TopP, int MaxTokens, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
public record UpdateAiConfigRequest(double Temperature, double TopP, int MaxTokens, bool IsActive);

public record PromptTemplateDto(Guid Id, string Name, string SystemPrompt, string UserPromptTemplate, int Version, bool IsActive, DateTime CreatedAt, DateTime? UpdatedAt);
public record CreatePromptTemplateRequest(string Name, string SystemPrompt, string UserPromptTemplate, bool IsActive);

public record AiConversationDto(Guid Id, Guid? UserId, string Username, string? IpAddress, int MessageCount, DateTime CreatedAt);
public record AiMessageDto(Guid Id, string Role, string Content, int TokenCount, long ResponseTimeMs, string? ModelName, DateTime CreatedAt);
public record AiConversationDetailDto(Guid Id, Guid? UserId, string Username, string? IpAddress, DateTime CreatedAt, List<AiMessageDto> Messages, AiEvaluationDto? Evaluation);

public record AiEvaluationDto(Guid Id, Guid ConversationId, int Rating, string? FeedbackText, double? AccuracyScore, DateTime EvaluatedAt);
public record CreateAiEvaluationRequest(Guid ConversationId, int Rating, string? FeedbackText, double? AccuracyScore);

public record SystemMetricsDto(double CpuUsage, double RamUsageTotalGb, double RamUsageUsedGb, double RamUsagePercent, int ActiveRequests, double AverageLatencyMs);
public record ServiceStatusDto(string Name, string Status, string Latency);
public record SystemMonitoringDto(SystemMetricsDto Metrics, List<ServiceStatusDto> Services, List<string> ErrorLogs);
