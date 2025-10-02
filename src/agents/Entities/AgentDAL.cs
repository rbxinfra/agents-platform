namespace Roblox.Platform.Agents.Entities;

using System;
using System.Data.SqlClient;
using System.Collections.Generic;

using Roblox.Entities.Mssql;
using Roblox.MssqlDatabases;

[Serializable]
internal class AgentDAL
{
    private const RobloxDatabase _Database = RobloxDatabase.RobloxUsers;

    public long ID { get; set; }
    public byte AgentTypeID { get; set; }
    public long AgentTargetID { get; set; }
    public DateTime Created { get; set; } = DateTime.MinValue;
    public DateTime? Updated { get; set; }

    private static AgentDAL BuildDAL(IDictionary<string, object> record)
    {
        return new AgentDAL
        {
            ID = Convert.ToInt64(record["ID"]),
            AgentTypeID = (byte)record["AgentTypeID"],
            AgentTargetID = record["AgentTargetID"] != null ? Convert.ToInt64(record["AgentTargetID"]) : default(long),
            Created = (DateTime)record["Created"],
            Updated = (DateTime?)record["Updated"]
        };
    }

    public static AgentDAL Get(long id)
    {
        if (id == default(long)) throw new ApplicationException("Required value not specified: ID.");

        return _Database.Get("Agents_GetAgentByID", id, BuildDAL);
    }

    public static AgentDAL GetByAgentTypeIdAndAgentTargetId(byte agentTypeId, long agentTargetId)
    {
        if (agentTypeId == default(byte)) throw new ApplicationException("Required value not specified: AgentTypeID.");
        if (agentTargetId == default(long)) throw new ApplicationException("Required value not specified: AgentTargetID.");

        var queryParameters = new SqlParameter[]
        {
            new SqlParameter("@AgentTypeID", agentTypeId),
            new SqlParameter("@AgentTargetID", agentTargetId)
        };

        return _Database.Lookup("Agents_GetAgentByAgentTypeIDAndAgentTargetID", BuildDAL, queryParameters);
    }
}
