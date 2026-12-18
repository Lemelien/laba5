using System.ComponentModel;
using System.Windows.Input;
using BusinessLogic;
using Shared;

namespace ViewModels
{
    public class AgentViewModel : ViewModel
    {
        private readonly ILogic _model;
        private AgentDto? _selectedAgent;
        private AgentDto _editor = new AgentDto();
        private string _filter = "";
        private string _status = "";
        private string _groups = "";

        public event Action? StatisticsRequested;

        public BindingList<AgentDto> Agents { get; set; } = new BindingList<AgentDto>();
        public string[] Ranks { get; } = new string[] { "A", "S" };
        public string[] Pictures { get; } = new string[] { "ben.png", "billy.png", "nicole.png", "anby.png", "nekomata.png", "koleda.png" };

        public AgentDto? SelectedAgent
        {
            get { return _selectedAgent; }
            set
            {
                _selectedAgent = value;
                OnPropertyChanged(nameof(SelectedAgent));
                if (value == null)
                    Editor = new AgentDto();
                else
                    Editor = _model.ReadById(value.Id) ?? new AgentDto();
            }
        }

        public AgentDto Editor
        {
            get { return _editor; }
            set
            {
                _editor = value;
                OnPropertyChanged(nameof(Editor));
            }
        }

        public string Filter
        {
            get { return _filter; }
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
            }
        }

        public string Status
        {
            get { return _status; }
            set
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public string Groups
        {
            get { return _groups; }
            set
            {
                _groups = value;
                OnPropertyChanged(nameof(Groups));
            }
        }

        public ICommand ListCommand { get; private set; } = null!;
        public ICommand FilterCommand { get; private set; } = null!;
        public ICommand GroupCommand { get; private set; } = null!;
        public ICommand NewCommand { get; private set; } = null!;
        public ICommand AddCommand { get; private set; } = null!;
        public ICommand UpdateCommand { get; private set; } = null!;
        public ICommand DeleteCommand { get; private set; } = null!;

        public AgentViewModel(ILogic model)
        {
            _model = model;
        }

        public override void Initialize(Action<ViewModel> callback)
        {
            _model.AgentAdded += OnAgentAdded;
            _model.AgentRemoved += OnAgentRemoved;
            _model.AgentUpdated += OnAgentUpdated;

            ListCommand = new RelayCommand(ShowAll);
            FilterCommand = new RelayCommand(FilterAgents);
            GroupCommand = new RelayCommand(ShowStatistics);
            NewCommand = new RelayCommand(NewAgent);
            AddCommand = new RelayCommand(AddAgent);
            UpdateCommand = new RelayCommand(UpdateAgent);
            DeleteCommand = new RelayCommand(DeleteAgent);

            RefreshAll();
            callback(this);
        }

        private void ShowAll()
        {
            Filter = "";
            RefreshAll();
        }

        private void FilterAgents()
        {
            DisplayAgents(_model.FilterByFaction(Filter));
        }

        private void ShowStatistics()
        {
            List<string> items = new List<string>();
            foreach (KeyValuePair<string, int> group in _model.GroupByAttribute())
                items.Add(group.Key + ": " + group.Value);
            Groups = string.Join("   /   ", items);
            StatisticsRequested?.Invoke();
        }

        private void NewAgent()
        {
            SelectedAgent = null;
            Editor = new AgentDto();
            Status = "Новый агент";
        }

        private void AddAgent()
        {
            try
            {
                _model.Add(Editor);
            }
            catch (Exception ex)
            {
                Status = "Ошибка: " + ex.Message;
            }
        }

        private void UpdateAgent()
        {
            if (Editor.Id == 0)
            {
                Status = "Выберите агента из списка.";
                return;
            }

            try
            {
                _model.Update(Editor);
            }
            catch (Exception ex)
            {
                Status = "Ошибка: " + ex.Message;
            }
        }

        private void DeleteAgent()
        {
            if (Editor.Id == 0)
            {
                Status = "Выберите агента из списка.";
                return;
            }
            try
            {
                if (!_model.Delete(Editor.Id))
                    Status = "Агент не найден.";
            }
            catch (Exception ex)
            {
                Status = "Ошибка: " + ex.Message;
            }
        }

        private void OnAgentAdded(object? sender, AgentEventArgs e)
        {
            RefreshAll(e.Agent.Id);
            Status = "Агент добавлен";
        }

        private void OnAgentRemoved(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            Status = "Агент удалён";
        }

        private void OnAgentUpdated(object? sender, AgentEventArgs e)
        {
            RefreshAll(e.Agent.Id);
            Status = "Изменения сохранены";
        }

        private void RefreshAll(int id = 0)
        {
            DisplayAgents(_model.ReadAll(), id);
        }

        private void DisplayAgents(List<AgentDto> agents, int id = 0)
        {
            SelectedAgent = null;
            Agents.Clear();
            foreach (AgentDto agent in agents)
                Agents.Add(agent);

            foreach (AgentDto agent in Agents)
            {
                if (agent.Id == id)
                {
                    SelectedAgent = agent;
                    break;
                }
            }

            if (SelectedAgent == null && Agents.Count > 0)
                SelectedAgent = Agents[0];

            Groups = "";
            Status = "Агентов: " + Agents.Count;
        }
    }
}
