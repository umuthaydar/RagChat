using MediatR;

namespace RagChat.Application.Interfaces;

public interface ICommand : IRequest;

public interface ICommand<out TResponse> : IRequest<TResponse>;
