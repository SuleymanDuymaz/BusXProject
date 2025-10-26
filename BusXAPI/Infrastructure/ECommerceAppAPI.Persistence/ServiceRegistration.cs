using Autofac;
using Autofac.Extras.DynamicProxy;
using BusXAPI.Application.Repositories.BusLayouts;
using BusXAPI.Application.Repositories.Journeys;
using BusXAPI.Application.Repositories.Stations;
using BusXAPI.Application.Repositories.Tickets;
using BusXAPI.Main.Utilities.Interceptors;
using BusXAPI.Persistence.Context;
using BusXAPI.Persistence.Repositories.BusLayouts;
using BusXAPI.Persistence.Repositories.Journeys;
using BusXAPI.Persistence.Repositories.Stations;
using BusXAPI.Persistence.Repositories.Tickets;
using Castle.DynamicProxy;
using Microsoft.EntityFrameworkCore;



namespace BusXAPI.Persistence
{
    public  class ServiceRegistration : Module
    {
        
        protected override void Load(ContainerBuilder builder)
        {




            builder.Register(c =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<BusXDbContext>();

             
                optionsBuilder.UseSqlite("Data Source=C:\\Users\\Monster\\source\\repos\\BUSX\\BusXAPI\\Data\\BusX.db");

                return new BusXDbContext(optionsBuilder.Options);
            }).SingleInstance();

            // Repositories
            builder.RegisterType<StationReadRepository>().As<IStationReadRepository>().InstancePerLifetimeScope();
            builder.RegisterType<StationWriteRepository>().As<IStationWriteRepository>().InstancePerLifetimeScope();

            builder.RegisterType<JourneyReadRepository>().As<IJourneyReadRepository>().InstancePerLifetimeScope();
            builder.RegisterType<JourneyWriteRepository>().As<IJourneyWriteRepository>().InstancePerLifetimeScope();

            builder.RegisterType<TicketReadRepository>().As<ITicketReadRepository>().InstancePerLifetimeScope();
            builder.RegisterType<TicketWriteRepository>().As<ITicketWriteRepository>().InstancePerLifetimeScope();

            builder.RegisterType<BusLayoutReadRepository>().As<IBusLayoutReadRepository>().InstancePerLifetimeScope();
            builder.RegisterType<BusLayoutWriteRepository>().As<IBusLayoutWriteRepository>().InstancePerLifetimeScope();

            

            // Aspect Interceptor yapılandırması
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();

            builder.RegisterAssemblyTypes(assembly).AsImplementedInterfaces()
                .EnableInterfaceInterceptors(new ProxyGenerationOptions()
                {
                    Selector = new AspectInterceptorSelector()
                }).SingleInstance();

        }

    }
}
