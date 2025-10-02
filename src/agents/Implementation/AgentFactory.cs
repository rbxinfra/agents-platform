namespace Roblox.Platform.Agents;

using System;
using System.Diagnostics.CodeAnalysis;

using Instrumentation;

/// <summary>
/// Factory to get or create Agents
/// </summary>
public class AgentFactory : IAgentFactory
{
    internal static Lazy<IAgentFactory> AgentFactoryLazy = new(() => new AgentFactory());

    /// <summary>
    /// A singleton instance of the <see cref="IAgentFactory" />
    /// </summary>
    public static IAgentFactory Singleton => AgentFactoryLazy.Value;

    /// <inheritdoc cref="IAgentFactory.Get(long)" />
    [Obsolete("Please use the instance method instead.")]
    public static IAgent Get(long agentId) => Singleton.Get(agentId);

    /// <inheritdoc cref="IAgentFactory.Get(long)" />
    IAgent IAgentFactory.Get(long agentId)
    {
        if (agentId <= default(long)) return null;

        return Entities.Agent.Get(agentId).Translate();
    }

    /// <inheritdoc cref="IAgentFactory.MustGet(long)" />
    public static IAgent MustGet(long agentId) => Singleton.MustGet(agentId);

    /// <inheritdoc cref="IAgentFactory.MustGet(long)" />
    IAgent IAgentFactory.MustGet(long agentId)
    {
        return Entities.Agent.MustGet(agentId).Translate();
    }

    /// <inheritdoc cref="IAgentFactory.GetByAgentTypeAndAgentTargetId(AgentType, long)" />
    /// <returns></returns>
    public static IAgent GetByAgentTypeAndAgentTargetId(AgentType agentType, long agentTargetId)
        => Singleton.GetByAgentTypeAndAgentTargetId(agentType, agentTargetId);

    /// <inheritdoc cref="IAgentFactory.GetByAgentTypeAndAgentTargetId(AgentType, long)" />
    IAgent IAgentFactory.GetByAgentTypeAndAgentTargetId(AgentType agentType, long agentTargetId)
    {
        if (agentTargetId <= default(long)) return null;

        return Entities.Agent.GetByAgentTypeIdAndAgentTargetId((byte)agentType, agentTargetId).Translate();
    }
}
