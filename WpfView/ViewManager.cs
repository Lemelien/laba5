using BusinessLogic;
using ViewModels;

namespace WpfView
{
    public class ViewManager
    {
        private readonly ViewModelManager _viewModelManager;

        public ViewManager(ILogic model)
        {
            _viewModelManager = new ViewModelManager(model);

            Register<AgentViewModel, MainWindow>();
            Register<StatisticsViewModel, StatisticsWindow>();

            _viewModelManager.ViewModelReady += OnViewModelReady;
            _viewModelManager.ViewModelCloseRequested += OnCloseRequested;
        }

        private static class ViewFactoryStorage<TViewModel> where TViewModel : ViewModel
        {
            public static Func<View>? CreateView { get; set; }
            public static View? CurrentView { get; set; }
        }

        public void Register<TViewModel, TView>()
            where TViewModel : ViewModel
            where TView : View, new()
        {
            ViewFactoryStorage<TViewModel>.CreateView = () => new TView();
        }

        public void ShowView<TViewModel>(TViewModel viewModel) where TViewModel : ViewModel
        {
            Func<View>? createView = ViewFactoryStorage<TViewModel>.CreateView;

            if (createView == null)
                throw new InvalidOperationException("View для данной ViewModel не зарегистрировано.");

            CloseView<TViewModel>();
            View view = createView();
            ViewFactoryStorage<TViewModel>.CurrentView = view;

            view.Closed += OnViewClosed;
            view.SetViewModel(viewModel);

            if (viewModel is StatisticsViewModel)
                view.Owner = ViewFactoryStorage<AgentViewModel>.CurrentView;

            view.Show();
        }

        private void OnViewClosed(object? sender, EventArgs e)
        {
            if (sender == ViewFactoryStorage<AgentViewModel>.CurrentView)
                ViewFactoryStorage<AgentViewModel>.CurrentView = null;
            if (sender == ViewFactoryStorage<StatisticsViewModel>.CurrentView)
                ViewFactoryStorage<StatisticsViewModel>.CurrentView = null;
        }

        public void CloseView<TViewModel>() where TViewModel : ViewModel
        {
            ViewFactoryStorage<TViewModel>.CurrentView?.Close();
            ViewFactoryStorage<TViewModel>.CurrentView = null;
        }

        public void Start()
        {
            _viewModelManager.Start();
        }

        private void OnViewModelReady(ViewModel viewModel)
        {
            if (viewModel is AgentViewModel agentViewModel)
                ShowView(agentViewModel);
            else if (viewModel is StatisticsViewModel statisticsViewModel)
                ShowView(statisticsViewModel);
        }

        private void OnCloseRequested(ViewModel viewModel)
        {
            if (viewModel is AgentViewModel)
                CloseView<AgentViewModel>();
            else if (viewModel is StatisticsViewModel)
                CloseView<StatisticsViewModel>();
        }
    }
}
