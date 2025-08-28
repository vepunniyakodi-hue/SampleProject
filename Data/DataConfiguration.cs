//using System.Reflection;
//using BusinessEntities;
//using Common;
//using Raven.Client;
////using Raven.Client.Document;
//using Raven.Client.Documents;
////using Raven.Client.Indexes;
//using Raven.Client.Documents.Indexes;
//using Raven.Client.Json.Serialization.NewtonsoftJson;
//using Newtonsoft.Json;
//using SimpleInjector;


//namespace Data
//{
//    public class DataConfiguration
//    {
//        public static void Initialize(Container container, Lifestyle lifestyle, bool createIndexes = true)
//        {
//            var assembly = typeof(DataConfiguration).Assembly;

//            container.RegisterSingleton<IListTypeLookup<Assembly>, ListTypeLookup<Assembly>>();

//            InitializeAssemblyInstancesService.RegisterAssemblyWithSerializableTypes(container, typeof(User).Assembly);
//            InitializeAssemblyInstancesService.RegisterAssemblyWithSerializableTypes(container, assembly);

//            InitializeAssemblyInstancesService.Initialize(container, lifestyle, assembly);
//            container.RegisterSingleton(() => InitializeDocumentStore(assembly, createIndexes));

//            container.Register(() =>
//                               {
//                                   var session = container.GetInstance<IDocumentStore>().OpenSession();
//                                   session.Advanced.MaxNumberOfRequestsPerSession = 5000;
//                                   return session;
//                               }, lifestyle);
//        }

//        private static IDocumentStore InitializeDocumentStore(Assembly assembly, bool createIndexes)
//        {
//            var documentStore = new DocumentStore
//            {
//                Urls = new[] { "http://localhost:8080/" },
//                Database = "SampleProject",
//                Conventions =
//               {
//                   UseOptimisticConcurrency = true,
//                   SaveEnumsAsIntegers = true
//               }
//            };

//            // Customize the JSON serializer using the 'Serialization' property of 'DocumentConventions'
//            documentStore.Conventions.Serialization = new NewtonsoftJsonSerializationConventions
//            {
//                CustomizeJsonSerializer = serializer =>
//                {
//                    serializer.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
//                    serializer.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
//                    serializer.DefaultValueHandling = DefaultValueHandling.Ignore;
//                    serializer.DateFormatHandling = DateFormatHandling.IsoDateFormat;
//                    serializer.NullValueHandling = NullValueHandling.Include;
//                }
//            };

//            documentStore.Initialize();

//            if (createIndexes)
//            {
//                IndexCreation.CreateIndexes(assembly, documentStore);
//            }

//            return documentStore;
//        }
//    }
//}
using BusinessEntities;
using Common;
using Data.Repositories;
using SimpleInjector;
using System.Reflection;
using System.Configuration;
using Raven.Client.Documents;
using System;
namespace Data
{
    public class DataConfiguration
    {
        public static void Initialize(Container container, Lifestyle lifestyle, bool createIndexes = true)
        {
            // Allow overriding registrations to prevent duplicate registration errors
            container.Options.AllowOverridingRegistrations = true;

            var setting = ConfigurationManager.AppSettings["UseInMemoryProvider"];
            var useInMemory = bool.TryParse(setting, out var result) && result;
            var assembly = typeof(DataConfiguration).Assembly;

            container.RegisterSingleton<IListTypeLookup<Assembly>, ListTypeLookup<Assembly>>();

            InitializeAssemblyInstancesService.RegisterAssemblyWithSerializableTypes(container, typeof(User).Assembly);
            InitializeAssemblyInstancesService.RegisterAssemblyWithSerializableTypes(container, assembly);

            InitializeAssemblyInstancesService.Initialize(container, lifestyle, assembly);

            if (useInMemory)
            {

                // Register in-memory repositories
                container.Register<IProductRepository, InMemoryProductRepository>(lifestyle);
                container.Register<IUserRepository, InMemoryUserRepository>(lifestyle);
                container.Register<IOrderRepository, InMemoryOrderRepository>(lifestyle);
            }
            else
            {
                container.RegisterSingleton(() => InitializeDocumentStore(assembly, createIndexes));
                container.Register(() =>
                {
                    var session = container.GetInstance<IDocumentStore>().OpenSession();
                    session.Advanced.MaxNumberOfRequestsPerSession = 5000;
                    return session;
                }, lifestyle);

                // Register RavenDB repositories
                container.Register<IUserRepository, UserRepository>(lifestyle);
                container.Register<IOrderRepository, OrderRepository>(lifestyle);
                container.Register<IProductRepository, ProductRepository>(lifestyle);
            }
        }

        private static object InitializeDocumentStore(Assembly assembly, bool createIndexes)
        {
            throw new NotImplementedException();
        }
    }
}
