namespace Avs.StaticSiteHosting.Shared.Contracts;

/// <summary>
/// An event for content plan generation
/// </summary>
/// <param name="UserId">User ID (from front-end)</param>
/// <param name="RequestId">Request ID</param>
/// <param name="UserInstructions">User input</param>
/// <param name="UploadSessionId">Upload session ID</param>
public record ContentGenerationPlanRequested(string UserId, Guid RequestId, string UserInstructions, string UploadSessionId);

/// <summary>
/// Represents an event which is fired when planner's work is done and
/// contains all instructions for a worker agent 
/// </summary>
/// <param name="RequestId">Request Id</param>
/// <param name="JobName">Job name</param>
/// <param name="JobInstructions">Job instructions</param>
/// <param name="TaskDetails">Job details (optional)</param>
public record ContentGenerationTaskRequested(
    string UserId,
    Guid RequestId, 
    string JobName,
    string JobInstructions, 
    string UploadSessionId, 
    string? TaskDetails,
    string? DestinationPath);

/// <summary>
/// Represents an event which is triggered when a content generation process starts.
/// </summary>
/// <param name="RequestId">Request ID</param>
/// <param name="UploadSessionId">Upload session ID</param>
public record ContentGenerationTaskStarted(
    Guid RequestId,
    string UploadSessionId);


/// <summary>
/// General event which occurs at different states of content generation plan running
/// </summary>
/// <param name="MessageId">Message ID</param>
/// <param name="UploadSessionId">Upload session ID</param>
/// <param name="State">Content processing state</param>
/// <param name="WorkerType">Message worker type: Planner or Task</param>
/// <param name="RequestId">Request ID</param>
/// <param name="Details">Optional details</param>
/// <param name="Operation">Message action behavior: what to do with message on the UI side</param>
public record ContentGenerationStateChanged(
    string UserId,
    string MessageId, 
    string UploadSessionId,
    ContentGenerationState State, 
    WorkerType WorkerType, 
    Guid RequestId, 
    string? Details = null,
    MessageOperation Operation = MessageOperation.Add);

/// <summary>
/// Represents an event which is fired when worker job fails
/// </summary>
/// <param name="RequestId">Request ID</param>
/// <param name="Details">Error details</param>
public record ContentGenerationTaskFailed(Guid RequestId, string Details);

/// <summary>
/// Represents an event which is fired when a single task is completed
/// </summary>
/// <param name="RequestId">Request Id</param>
/// <param name="ContentFiles">Result content file names</param>
public record ContentGenerationTaskCompleted(
    string UserId,
    string MessageId,
    Guid RequestId, 
    GeneratedFile[] ContentFiles, 
    string? UploadSessionId, 
    string? DestinationPath);

public record GeneratedFile(string FileName, long Size);

public enum ContentGenerationState
{
    Started,
    Completed,
    Failed
}

public enum WorkerType
{
    Plan,
    Task
}

public enum MessageOperation
{
    Add,
    Update,
    Delete,
}