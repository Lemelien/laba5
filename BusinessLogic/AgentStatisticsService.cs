using Model;
using DataAccessLayer;

namespace BusinessLogic
{
    public class AgentStatisticsService
    {
        private readonly IRepository<Agent> _repository;

        public AgentStatisticsService(IRepository<Agent> repository)
        {
            _repository = repository;
        }

        public List<Agent> FilterByFaction(string faction)
        {
            List<Agent> result = new List<Agent>();
            foreach (Agent agent in _repository.ReadAll())
            {
                if (agent.Faction.Contains(faction.Trim(), StringComparison.OrdinalIgnoreCase))
                    result.Add(agent);
            }
            return result;
        }

        public Dictionary<string, int> GroupByAttribute()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (Agent agent in _repository.ReadAll())
            {
                if (result.ContainsKey(agent.Attribute))
                    result[agent.Attribute]++;
                else
                    result.Add(agent.Attribute, 1);
            }
            return result;
        }
    }
}
