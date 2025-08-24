using System;
using System.Collections.Generic;
using System.Linq;
using BusinessEntities;
using Common;
//using Raven.Abstractions.Data;
using Raven.Client;
using Raven.Client.Documents.Indexes;
using Raven.Client.Documents.Session;
//using Raven.Client.Indexes;

namespace Data.Repositories
{
    [AutoRegister]
    public class Repository<T> : IRepository<T> where T : IdObject
    {
        private readonly IDocumentSession _documentSession;

        public Repository(IDocumentSession documentSession)
        {
            _documentSession = documentSession;
        }

        public void Save(T entity)
        {
            _documentSession.Store(entity);
        }

        public void Delete(T entity)
        {
            _documentSession.Delete(entity);
        }

        public T Get(Guid id)
        {
            // Convert the Guid to a string before passing it to the Load method
            return _documentSession.Load<T>(id.ToString());
        }

        protected void DeleteAll<TIndex>() where TIndex : AbstractIndexCreationTask<T>
        {
            var indexName = typeof(TIndex).Name;

            // Fix: Replace the incorrect method call with a valid query execution
            var query = new Raven.Client.Documents.Queries.IndexQuery
            {
                Query = $"from index '{indexName}'"
            };

            _documentSession.Advanced.DocumentStore.Operations.Send(
                new Raven.Client.Documents.Operations.DeleteByQueryOperation(query)
            );
        }
    }
}