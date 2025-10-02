namespace Roblox.Platform.Agents.Entities;

using System;
using System.Collections.Generic;

using Roblox.Data;
using Roblox.Caching;
using Roblox.Data.Interfaces;

internal class Agent : IRobloxEntity<long, AgentDAL>
{
    private AgentDAL _EntityDAL;

    public long ID
    {
        get { return _EntityDAL.ID; }
    }

    public byte AgentTypeID
    {
        get { return _EntityDAL.AgentTypeID; }
        set { _EntityDAL.AgentTypeID = value; }
    }

    public long AgentTargetID
    {
        get { return _EntityDAL.AgentTargetID; }
        set { _EntityDAL.AgentTargetID = value; }
    }

    public DateTime Created
    {
        get { return _EntityDAL.Created; }
    }

    public Agent()
    {
        _EntityDAL = new AgentDAL();
    }

    public Agent(AgentDAL dal)
    {
        _EntityDAL = dal;
    }

    public static Agent Get(long id)
    {
        return EntityHelper.GetEntity<long, AgentDAL, Agent>(EntityCacheInfo, id, () => AgentDAL.Get(id));
    }

    public static Agent GetByAgentTypeIdAndAgentTargetId(byte agentTypeId, long agentTargetId)
    {
        return EntityHelper.GetEntityByLookup<long, AgentDAL, Agent>(
            EntityCacheInfo, 
            string.Format("AgentTypeID:{0}_AgentTargetID:{1}", agentTypeId, agentTargetId),
            () => AgentDAL.GetByAgentTypeIdAndAgentTargetId(agentTypeId, agentTargetId)
        );
    }

    public static Agent MustGet(long id)
    {
        return EntityHelper.MustGet(id, Get);
    }

    #region IRobloxEntity Members

    /// <inheritdoc/>
    public void Construct(AgentDAL dal)
    {
        _EntityDAL = dal;
    }

    public object GetSerializable()
    {
        return _EntityDAL;
    }


    #endregion IRobloxEntity Members

    #region ICacheableObject Members

    /// <inheritdoc/>
    public CacheInfo CacheInfo
    {
        get { return EntityCacheInfo; }
    }

    /// <inheritdoc/>
    public static CacheInfo EntityCacheInfo = new CacheInfo(
        new CacheabilitySettings(false, false, true, true, false, false),
        typeof(AgentDAL).Name,
        true
    );

    public IEnumerable<string> BuildEntityIDLookups()
    {
        yield return string.Format("AgentTypeID:{0}_AgentTargetID:{1}", AgentTypeID, AgentTargetID);
        yield break;
    }

    public IEnumerable<StateToken> BuildStateTokenCollection()
    {
        yield break;
    }

    #endregion ICacheableObject Members
}
