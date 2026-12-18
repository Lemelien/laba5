using BusinessLogic;
using Ninject;
using System.Windows;
using WpfView;

namespace AppWork
{
    public class StartProgram
    {
        [STAThread]
        public static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic model = kernel.Get<ILogic>();

            App app = new App();
            app.ShutdownMode = ShutdownMode.OnLastWindowClose;

            ViewManager viewManager = new ViewManager(model);
            viewManager.Start();
            app.Run();

            kernel.Dispose();
        }
    }
}
