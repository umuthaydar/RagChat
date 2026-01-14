using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RagChat.Domain.Entities.Identity;
using RagChat.Domain.Entities.Workspace;
using RagChat.Domain.Enums;

namespace RagChat.Infrastructure.Persistence.Seed;

public class DataSeeder
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;
    private readonly RagChatDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(
        UserManager<User> userManager,
        RoleManager<Role> roleManager,
        RagChatDbContext context,
        ILogger<DataSeeder> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        _logger.LogInformation("🌱 Starting data seeding...");

        try
        {
            await SeedRolesAsync();
            
            var adminUser = await SeedAdminUserAsync();
            
            var defaultWorkspace = await SeedDefaultWorkspaceAsync();
            
            await AssignUserToWorkspaceAsync(adminUser, defaultWorkspace);
            
            _logger.LogInformation("✅ Data seeding completed successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ An error occurred during data seeding.");
            throw;
        }
    }

    private async Task SeedRolesAsync()
    {
        string[] roles = { "SystemAdmin", "Admin" ,"PlatformUser" };

        foreach (var roleName in roles)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                _logger.LogInformation("Seeding role: {Role}", roleName);
                await _roleManager.CreateAsync(new Role { Name = roleName });
            }
        }
    }

    private async Task<User> SeedAdminUserAsync()
    {
        var adminEmail = "admin@example.com";
        var adminUser = await _userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            _logger.LogInformation("Seeding admin user: {Email}", adminEmail);
            
            adminUser = new User
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Admin",
                CreatedAt = DateTimeOffset.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            var result = await _userManager.CreateAsync(adminUser, "Admin123!*");
            
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "SystemAdmin");
                _logger.LogInformation("Admin user created successfully.");
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to create admin user: {Errors}", errors);
                throw new Exception($"Failed to create admin user: {errors}");
            }
        }

        return adminUser;
    }

    private async Task<Workspace> SeedDefaultWorkspaceAsync()
    {
        if (!await _context.Workspaces.AnyAsync())
        {
            _logger.LogInformation("Seeding default workspace.");
            
            var workspace = new Workspace
            {
                Id = Guid.NewGuid(),
                Name = "Default Company",
                Description = "Default workspace for the system.",
                CreatedAt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            await _context.Workspaces.AddAsync(workspace);
            await _context.SaveChangesAsync();
            
            return workspace;
        }

        return await _context.Workspaces.OrderBy(w => w.CreatedAt).FirstAsync();
    }

    private async Task AssignUserToWorkspaceAsync(User user, Workspace workspace)
    {
        if (user == null || workspace == null) return;

        var isMember = await _context.WorkspaceUsers
            .IgnoreQueryFilters()
            .AnyAsync(wu => wu.UserId == user.Id && wu.WorkspaceId == workspace.Id);

        if (!isMember)
        {
            _logger.LogInformation("Assigning admin user to default workspace as Owner.");
            
            var workspaceUser = new WorkspaceUser
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                WorkspaceId = workspace.Id,
                Role = WorkspaceRole.Owner,
                CreatedAt = DateTimeOffset.UtcNow,
                IsDeleted = false
            };

            await _context.WorkspaceUsers.AddAsync(workspaceUser);
            await _context.SaveChangesAsync();
        }
    }
}