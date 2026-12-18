using BusinessLogic;
using System.Windows.Input;

namespace ViewModels
{
    public class StatisticsViewModel : ViewModel
    {
        private readonly ILogic _model;
        public List<KeyValuePair<string, int>> Groups { get; private set; } = new List<KeyValuePair<string, int>>();
        public ICommand BackCommand { get; private set; } = null!;
        public event Action? BackRequested;

        public StatisticsViewModel(ILogic model)
        {
            _model = model;
        }

        public override void Initialize(Action<ViewModel> callback)
        {
            Groups = new List<KeyValuePair<string, int>>(_model.GroupByAttribute());
            BackCommand = new RelayCommand(Back);
            callback(this);
        }

        private void Back()
        {
            BackRequested?.Invoke();
        }
    }
}
