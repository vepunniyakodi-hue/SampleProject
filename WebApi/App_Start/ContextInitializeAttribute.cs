using System;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Filters;
using Raven.Client;
using Raven.Client.Documents.Session;

namespace WebApi.App_Start
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ContextInitializeAttribute : ActionFilterAttribute
    {
        //public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        //{
        //    var container = GlobalConfiguration.Configuration.DependencyResolver;
        //    var method = actionExecutedContext.Request.Method;
        //    if (method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Delete)
        //    {
        //        var session = (IDocumentSession)container.GetService(typeof(IDocumentSession));
        //        if (session != null)
        //        {
        //            session.SaveChanges();
        //        }
        //        else
        //        {
        //            // Optionally log or handle the missing session case here
        //            // e.g., throw new InvalidOperationException("IDocumentSession is not resolved.");
        //        }
        //    }
        //}

        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            // No need to save changes for in-memory repositories
        }

    }
}