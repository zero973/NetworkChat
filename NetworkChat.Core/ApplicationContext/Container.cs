using Castle.MicroKernel.Registration;
using Castle.Windsor;
using NetworkChat.Core.Services;
using NetworkChat.Core.Services.Impl;

namespace NetworkChat.Core.ApplicationContext
{
    public static class Container
    {

        /// <summary>
        /// DI контейнер
        /// </summary>
        public static IWindsorContainer IocContainer { get; } = new WindsorContainer();

        public static void InitContainer()
        {
            RegisterServices();
        }

        private static void RegisterServices()
        {
            IocContainer.Register(Component.For<ILogger>().ImplementedBy<Logger>().LifestyleSingleton());
            IocContainer.Register(Component.For<IBroadcastServer>().ImplementedBy<BroadcastServer>().LifestyleSingleton());
            IocContainer.Register(Component.For<IMessageService>().ImplementedBy<MessageService>().LifestyleSingleton());
            IocContainer.Register(Component.For<IUserService>().ImplementedBy<UserService>().LifestyleSingleton());
        }

    }
}