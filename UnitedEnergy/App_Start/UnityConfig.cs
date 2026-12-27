using System;
using Unity;
using Unity.AspNet.Mvc;
using UnitedEnergy.Entities;
using UnitedEnergy.Repository.Class;
using UnitedEnergy.Repository.Interface;

namespace UnitedEnergy
{
    public static class UnityConfig
    {
        private static readonly Lazy<IUnityContainer> container = new Lazy<IUnityContainer>(() =>
        {
            var unity = new UnityContainer();
            RegisterTypes(unity);
            return unity;
        });

        public static IUnityContainer Container => container.Value;

        /// <summary>Register every new repository here.</summary>
        public static void RegisterTypes(IUnityContainer container)
        {
            // One DbContext per web request, disposed when the request ends.
            container.RegisterType<AcuteEntities>(new PerRequestLifetimeManager());

            container.RegisterType<IContactRepository, ContactRepository>();
            container.RegisterType<IQuoteRepository, QuoteRepository>();
            container.RegisterType<IBlogRepository, BlogRepository>();
        }
    }
}
