using BusinessLogic;

namespace ViewModels
{
    public class ViewModelManager
    {
        private readonly ILogic _model;
        private StatisticsViewModel? _statistics;

        public event Action<ViewModel>? ViewModelReady;
        public event Action<ViewModel>? ViewModelCloseRequested;

        public ViewModelManager(ILogic model)
        {
            _model = model;
        }

        public void Start()
        {
            AgentViewModel viewModel = new AgentViewModel(_model);
            viewModel.StatisticsRequested += OpenStatistics;
            viewModel.Initialize(OnViewModelReady);
        }

        private void OpenStatistics()
        {
            _statistics = new StatisticsViewModel(_model);
            _statistics.BackRequested += CloseStatistics;
            _statistics.Initialize(OnViewModelReady);
        }

        private void CloseStatistics()
        {
            if (_statistics != null)
                OnCloseRequested(_statistics);
            _statistics = null;
        }

        private void OnViewModelReady(ViewModel viewModel)
        {
            ViewModelReady?.Invoke(viewModel);
        }

        private void OnCloseRequested(ViewModel viewModel)
        {
            ViewModelCloseRequested?.Invoke(viewModel);
        }
    }
}
