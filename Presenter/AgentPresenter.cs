using BusinessLogic;
using Shared;

namespace Presenter
{
    public class AgentPresenter
    {
        private readonly IView _view;
        private readonly ILogic _model;

        public AgentPresenter(IView view, ILogic model)
        {
            _view = view;
            _model = model;

            _view.AddRequested += OnAddRequested;
            _model.AgentAdded += OnAgentAdded;

            _view.DeleteRequested += OnDeleteRequested;
            _model.AgentRemoved += OnAgentRemoved;

            _view.UpdateRequested += OnUpdateRequested;
            _model.AgentUpdated += OnAgentUpdated;

            _view.ListRequested += OnListRequested;
            _view.ReadRequested += OnReadRequested;
            _view.FilterRequested += OnFilterRequested;
            _view.GroupRequested += OnGroupRequested;
        }

        private void OnAddRequested(object? sender, AgentEventArgs e)
        {
            _model.Add(e.Agent);
        }

        private void OnAgentAdded(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент добавлен.");
        }

        private void OnDeleteRequested(object? sender, AgentEventArgs e)
        {
            if (!_model.Delete(e.Agent.Id))
                _view.DisplayError("Агент не найден.");
        }

        private void OnAgentRemoved(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент удалён.");
        }

        private void OnUpdateRequested(object? sender, AgentEventArgs e)
        {
            _model.Update(e.Agent);
        }

        private void OnAgentUpdated(object? sender, AgentEventArgs e)
        {
            RefreshAll();
            _view.DisplayMessage("Агент изменён.");
        }

        private void OnListRequested(object? sender, EventArgs e)
        {
            RefreshAll();
        }

        private void OnReadRequested(object? sender, AgentEventArgs e)
        {
            _view.DisplayAgent(_model.ReadById(e.Agent.Id));
        }

        private void OnFilterRequested(object? sender, AgentEventArgs e)
        {
            _view.DisplayList(_model.FilterByFaction(e.Agent.Faction));
        }

        private void OnGroupRequested(object? sender, EventArgs e)
        {
            _view.DisplayGroups(_model.GroupByAttribute());
        }

        private void RefreshAll()
        {
            _view.DisplayList(_model.ReadAll());
        }
    }
}
