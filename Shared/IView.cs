namespace Shared
{
    public interface IView
    {
        event EventHandler? ListRequested;
        event EventHandler<AgentEventArgs>? ReadRequested;
        event EventHandler<AgentEventArgs>? AddRequested;
        event EventHandler<AgentEventArgs>? UpdateRequested;
        event EventHandler<AgentEventArgs>? DeleteRequested;
        event EventHandler<AgentEventArgs>? FilterRequested;
        event EventHandler? GroupRequested;

        void DisplayList(List<AgentDto> agents);
        void DisplayAgent(AgentDto? agent);
        void DisplayMessage(string text);
        void DisplayError(string text);
        void DisplayGroups(Dictionary<string, int> groups);
    }
}
