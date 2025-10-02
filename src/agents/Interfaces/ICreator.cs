namespace Roblox.Platform.Agents;

/// <summary>
/// Interface representing any creator entity
/// </summary>
/// <remarks>
/// The only 2 entities that are creators are Users and Groups
/// </remarks>
public interface ICreator
{
    /// <summary>
    /// Gets the ID of the creator
    /// </summary>
    long ID { get; }

    /// <summary>
    /// Gets the name of the creator
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the type of the creator
    /// </summary>
    /// <remarks>
    /// This is the same as <see cref="IAgent.AgentType"/>
    /// </remarks>
    AgentType CreatorType { get; }

    /// <summary>
    /// Gets the <see cref="IAgent.Id"/> of the creator
    /// </summary>
    /// <returns>The <see cref="IAgent.Id"/> of the creator</returns>
    long GetAgentID();
}
