namespace Shared
{
    public class AgentEventArgs : EventArgs
    {
        public AgentDto Agent { get; }

        public AgentEventArgs(AgentDto agent)
        {
            Agent = agent;
        }
    }
}
