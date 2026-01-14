using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using RagChat.Application.Common;
using RagChat.Application.Extensions;
using RagChat.Application.Interfaces;
using RagChat.Application.Models;
using RagChat.Domain.Entities.Identity;

namespace RagChat.Application.Features.Users.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;

    public GetCurrentUserQueryHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService,
        IMapper mapper,
        IDistributedCache cache)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
        _mapper = mapper;
        _cache = cache;
    }

    public async Task<Result<UserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (userId is null || userId == Guid.Empty)
            return Result<UserDto>.Failure(Error.Validation("User ID not found via token."));

        string cacheKey = $"user_profile_{userId}";

        var cachedDto = await _cache.GetAsync<UserDto>(cacheKey, cancellationToken);
        if (cachedDto != null)
        {
            return Result<UserDto>.Success(cachedDto);
        }

        var user = await _userManager.FindByIdAsync(userId.Value.ToString());
        if (user == null) 
            return Result<UserDto>.Failure(Error.NotFound("User", userId.Value));
        
        var dto = _mapper.Map<UserDto>(user);

        await _cache.SetAsync(cacheKey, dto, TimeSpan.FromHours(1), cancellationToken);

        return Result<UserDto>.Success(dto);
    }
}