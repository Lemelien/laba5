using Shared;

namespace BusinessLogic
{
    public interface ILogic
    {
        event EventHandler<AgentEventArgs>? AgentAdded;
        event EventHandler<AgentEventArgs>? AgentRemoved;
        event EventHandler<AgentEventArgs>? AgentUpdated;

        void Add(AgentDto agent);
        bool Delete(int id);
        List<AgentDto> ReadAll();
        AgentDto? ReadById(int id);
        void Update(AgentDto agent);
        List<AgentDto> FilterByFaction(string faction);
        Dictionary<string, int> GroupByAttribute();
    }
}
