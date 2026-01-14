using RagChat.Domain.Common;

namespace RagChat.Application.Repositories;

public interface IRepository<TEntity, TId> where TEntity : class, IEntity<TId> where TId : notnull;
