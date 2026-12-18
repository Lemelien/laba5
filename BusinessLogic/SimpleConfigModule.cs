using DataAccessLayer;
using Model;
using Ninject.Modules;

namespace BusinessLogic
{
    public class SimpleConfigModule : NinjectModule
    {
        private bool _isEntityFramework = true;

        public override void Load()
        {
            if (_isEntityFramework)
            {
                Bind<IRepository<Agent>>().To<EntityRepository<Agent>>().InSingletonScope();
            }
            else
            {
                Bind<IRepository<Agent>>().To<DapperRepository<Agent>>().InSingletonScope();
            }

            Bind<AgentStatisticsService>().ToSelf();
            Bind<ILogic>().To<Logic>();
        }
    }
}
