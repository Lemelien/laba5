using DataAccessLayer;
using Model;
using Shared;

namespace BusinessLogic
{
    public class Logic : ILogic
    {
        private readonly IRepository<Agent> _repository;
        private readonly AgentStatisticsService _statisticsService;

        public event EventHandler<AgentEventArgs>? AgentAdded;
        public event EventHandler<AgentEventArgs>? AgentRemoved;
        public event EventHandler<AgentEventArgs>? AgentUpdated;

        public Logic(IRepository<Agent> repository, AgentStatisticsService statisticsService)
        {
            _repository = repository;
            _statisticsService = statisticsService;
        }

        public void Add(AgentDto agent)
        {
            Agent newAgent = ToAgent(agent);
            Validate(newAgent);
            newAgent.Id = 0;
            _repository.Add(newAgent);
            AgentAdded?.Invoke(this, new AgentEventArgs(ToDto(newAgent)));
        }

        public bool Delete(int id)
        {
            Agent? agent = _repository.ReadById(id);
            if (agent == null)
                return false;
            _repository.Delete(id);
            AgentRemoved?.Invoke(this, new AgentEventArgs(ToDto(agent)));
            return true;
        }

        public List<AgentDto> ReadAll()
        {
            List<AgentDto> result = new List<AgentDto>();
            foreach (Agent agent in _repository.ReadAll())
                result.Add(ToDto(agent));
            return result;
        }

        public AgentDto? ReadById(int id)
        {
            Agent? agent = _repository.ReadById(id);
            if (agent == null)
                return null;
            return ToDto(agent);
        }

        public void Update(AgentDto agent)
        {
            Agent changedAgent = ToAgent(agent);
            Validate(changedAgent);
            if (_repository.ReadById(agent.Id) == null)
                throw new ArgumentException("Агент не найден.");
            _repository.Update(changedAgent);
            AgentUpdated?.Invoke(this, new AgentEventArgs(ToDto(changedAgent)));
        }

        public List<AgentDto> FilterByFaction(string faction)
        {
            List<AgentDto> result = new List<AgentDto>();
            foreach (Agent agent in _statisticsService.FilterByFaction(faction))
                result.Add(ToDto(agent));
            return result;
        }

        public Dictionary<string, int> GroupByAttribute()
        {
            return _statisticsService.GroupByAttribute();
        }

        private AgentDto ToDto(Agent agent)
        {
            return new AgentDto
            {
                Id = agent.Id,
                Name = agent.Name,
                Faction = agent.Faction,
                Attribute = agent.Attribute,
                Specialty = agent.Specialty,
                Rank = agent.Rank,
                ImageFile = agent.ImageFile
            };
        }

        private Agent ToAgent(AgentDto agent)
        {
            return new Agent
            {
                Id = agent.Id,
                Name = agent.Name.Trim(),
                Faction = agent.Faction.Trim(),
                Attribute = agent.Attribute.Trim(),
                Specialty = agent.Specialty.Trim(),
                Rank = agent.Rank,
                ImageFile = agent.ImageFile.Trim()
            };
        }

        private void Validate(Agent agent)
        {
            if (string.IsNullOrWhiteSpace(agent.Name) || string.IsNullOrWhiteSpace(agent.Faction) ||
                string.IsNullOrWhiteSpace(agent.Attribute) || string.IsNullOrWhiteSpace(agent.Specialty))
                throw new ArgumentException("Заполните имя, фракцию, атрибут и специализацию.");
            if (agent.Rank != "A" && agent.Rank != "S")
                throw new ArgumentException("Ранг должен быть A или S.");
        }
    }
}
