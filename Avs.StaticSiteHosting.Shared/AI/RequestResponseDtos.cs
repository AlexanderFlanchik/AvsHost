using System.Text.Json.Serialization;

namespace Avs.StaticSiteHosting.Shared.AI;

public class OpenAiCompletionRequest
{
    /// <summary>
    /// LLM name (vendor/model format)
    /// </summary>
    public string Model { get; set; } = null!;
    
    /// <summary>
    /// Checks if a stream response is requested
    /// </summary>
    public bool Stream { get; set; }

    /// <summary>
    /// A collection of request messages
    /// </summary>
    public RequestMessage[] Messages { get; set; } = [];
    
    /// <summary>
    /// Tools
    /// </summary>
    public Tool[]? Tools { get; set; }
}

public class RequestMessage
{
    /// <summary>
    /// Role
    /// </summary>
    public string Role { get; set; } = null!;

    /// <summary>
    /// Message content
    /// </summary>
    public string Content { get; set; } = null!;
}

public class Tool
{
    /// <summary>
    /// Type (e.g. "function")
    /// </summary>
    public string Type { get; set; } = null!;
    
    /// <summary>
    /// Function
    /// </summary>
    public FunctionDef Function { get; set; } = null!;
}

public class FunctionDef
{
    /// <summary>
    /// Function name
    /// </summary>
    public required string Name { get; set; }
    
    /// <summary>
    /// Description
    /// </summary>
    public required string Description { get; set; }
    
    /// <summary>
    /// An object that represents parameters of function
    /// </summary>
    public required FunctionParams Parameters { get; set; }
}

public class FunctionParams
{
    /// <summary>
    /// Type (e.g. "object")
    /// </summary>
    public string Type { get; set; } = "object";
    
    /// <summary>
    /// Properties
    /// </summary>
    public IDictionary<string, Prop> Properties { get; set; } = new Dictionary<string, Prop>();
}

public class Prop
{
    /// <summary>
    /// Prop type
    /// </summary>
    public string Type { get; set; } = "string";
    
    /// <summary>
    /// Description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Enum (optional)
    /// </summary>
    public string[]? Enum { get; set; }
}

public class ResponseMessage
{
    /// <summary>
    /// Role
    /// </summary>
    public string Role { get; set; } = null!;
    
    /// <summary>
    /// Message content
    /// </summary>
    public string? Content { get; set; } 
    
    /// <summary>
    /// Tool call response
    /// </summary>
    [JsonPropertyName("tool_calls")]
    public ToolCall[]? ToolCalls { get; set; }
}

/// <summary>
/// OpenAI completion response object 
/// </summary>
public class OpenAiCompletionResponse
{
    /// <summary>
    /// Choices
    /// </summary>
    public Choice[] Choices { get; set; } = [];
}

/// <summary>
/// Choice ofbject in response
/// </summary>
/// <param name="Message">Message object (with content/tool calls)</param>
public record Choice(ResponseMessage Message);

/// <summary>
/// Represents tool call response
/// </summary>
public class ToolCall
{
    /// <summary>
    /// Type
    /// </summary>
    public string Type { get; set; } = "function";
    
    /// <summary>
    /// Function
    /// </summary>
    public FunctionResponse Function { get; set; } = null!;
}

/// <summary>
///  Function response object
/// </summary>
public class FunctionResponse
{
    /// <summary>
    /// Function name
    /// </summary>
    public string Name { get; set; } = null!;
    
    /// <summary>
    /// Arguments (JSON object with results)
    /// </summary>
    public string Arguments { get; set; } = null!;
}