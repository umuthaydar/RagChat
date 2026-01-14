    using MediatR;
    using Microsoft.AspNetCore.Identity;
    using RagChat.Application.Common;
using RagChat.Application.Interfaces.Caching;
using RagChat.Domain.Entities.Identity;

    namespace RagChat.Application.Features.Users.Commands.Create;

    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly ICacheService _cacheService;

        public CreateUserCommandHandler(
            UserManager<User> userManager,
            RoleManager<Role> roleManager,
            ICacheService cacheService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _cacheService = cacheService;
        }

        public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return Result<Guid>.Failure(Error.General("User.DuplicateEmail", "Email is already taken."));
            }

            if (request.Roles != null && request.Roles.Any())
            {
                foreach (var roleName in request.Roles)
                {
                    if (!await _roleManager.RoleExistsAsync(roleName))
                    {
                        return Result<Guid>.Failure(Error.NotFound("Role", $"Role '{roleName}' does not exist."));
                    }
                }
            }

            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                IsDeleted = false,
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return Result<Guid>.Failure(Error.General("User.CreationFailed", $"User creation failed: {errors}"));
            }

            if (request.Roles != null && request.Roles.Any())
            {
                var roleResult = await _userManager.AddToRolesAsync(user, request.Roles);
                
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    return Result<Guid>.Failure(Error.General("User.RoleAssignmentFailed", $"Failed to assign roles: {errors}"));
                }
            }

            await _cacheService.RemoveByPrefixAsync($"workspaces_user_{user.Id}_", cancellationToken);

            return Result<Guid>.Success(user.Id);
        }
    }