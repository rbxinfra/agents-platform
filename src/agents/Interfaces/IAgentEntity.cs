namespace Roblox.Platform.Agents;

using Roblox.Entities;

/// <summary>
/// Interface representing an Agent entity
/// </summary>
internal interface IAgentEntity : IEntity<long>
{
    /// <summary>
    /// The Agent Type enum, either User or Group
    /// </summary>
    AgentType AgentType { get; }

    /// <summary>
    /// The Agent Target ID, either the User ID or the Group ID, depending on the Agent Type
    /// </summary>
    long AgentTargetId { get; }
}
