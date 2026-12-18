using BusinessLogic;
using Ninject;
using ConsoleView;
using WinFormsView;

namespace Presenter
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic model = kernel.Get<ILogic>();

            if (args.Length > 0 && args[0] == "--console")
            {
                ConsoleMenu view = new ConsoleMenu();
                AgentPresenter presenter = new AgentPresenter(view, model);
                view.Run();
            }
            else
            {
                Starter.Initialize();
                MainForm view = new MainForm();
                AgentPresenter presenter = new AgentPresenter(view, model);
                Starter.StartForm(view);
            }

            kernel.Dispose();
        }
    }
}
