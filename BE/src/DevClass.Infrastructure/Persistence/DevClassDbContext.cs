using DevClass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevClass.Infrastructure.Persistence;

public class DevClassDbContext : DbContext
{
    public DevClassDbContext(DbContextOptions<DevClassDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomParticipant> RoomParticipants => Set<RoomParticipant>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<CodeState> CodeStates => Set<CodeState>();
    public DbSet<CodeChange> CodeChanges => Set<CodeChange>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<SupportRequest> SupportRequests => Set<SupportRequest>();
    public DbSet<SessionHighlightPermission> SessionHighlightPermissions => Set<SessionHighlightPermission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DevClassDbContext).Assembly);
    }
}