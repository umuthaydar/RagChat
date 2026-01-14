using MediatR;

namespace RagChat.Application.Interfaces;

public interface IQuery<out TResponse> : IRequest<TResponse>;
