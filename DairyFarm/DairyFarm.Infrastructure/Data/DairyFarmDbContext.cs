using System;
using System.Collections.Generic;
using DairyFarm.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace DairyFarm.Infrastructure.Data;

public partial class DairyFarmDbContext : DbContext
{
    public DairyFarmDbContext(DbContextOptions<DairyFarmDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<AppUserRole> AppUserRoles { get; set; }

    public virtual DbSet<Collector> Collectors { get; set; }

    public virtual DbSet<ContactVerificationChallenge> ContactVerificationChallenges { get; set; }

    public virtual DbSet<DeviceRegistration> DeviceRegistrations { get; set; }

    public virtual DbSet<Farmer> Farmers { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<PersonAddress> PersonAddresses { get; set; }

    public virtual DbSet<ProductCustomer> ProductCustomers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<UserSession> UserSessions { get; set; }

    public virtual DbSet<FarmerCollectorAssignment> FarmerCollectorAssignments { get; set; }

    public virtual DbSet<MilkCollection> MilkCollections { get; set; }

    public virtual DbSet<ApplicationSetting> ApplicationSettings   { get; set; }

    public virtual DbSet<ApplicationSettingHistory> ApplicationSettingHistory    { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasIndex(e => e.PersonId, "UQ_AppUsers_PersonId").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AppUsers_CreatedAtUtc");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_AppUsers_IsActive");
            entity.Property(e => e.LastLoginAtUtc).HasPrecision(0);
            entity.Property(e => e.LockedUntilUtc).HasPrecision(0);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.SecurityStamp).HasDefaultValueSql("(newid())", "DF_AppUsers_SecurityStamp");
            entity.Property(e => e.UpdatedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.Person).WithOne(p => p.AppUser)
                .HasForeignKey<AppUser>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUsers_People");
        });

        modelBuilder.Entity<AppUserRole>(entity =>
        {
            entity.HasKey(e => new { e.AppUserId, e.RoleId });

            entity.Property(e => e.AssignedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_AppUserRoles_AssignedAtUtc");

            entity.HasOne(d => d.AppUser).WithMany(p => p.AppUserRoleAppUsers)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserRoles_AppUsers");

            entity.HasOne(d => d.AssignedByAppUser).WithMany(p => p.AppUserRoleAssignedByAppUsers)
                .HasForeignKey(d => d.AssignedByAppUserId)
                .HasConstraintName("FK_AppUserRoles_AssignedBy");

            entity.HasOne(d => d.Role).WithMany(p => p.AppUserRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppUserRoles_Roles");
        });

        modelBuilder.Entity<Collector>(entity =>
        {
            entity.HasIndex(e => e.CollectorCode, "UQ_Collectors_CollectorCode").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ_Collectors_PersonId").IsUnique();

            entity.Property(e => e.CollectorCode).HasMaxLength(30);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Collectors_CreatedAtUtc");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Collectors_IsActive");
            entity.Property(e => e.JoinedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Collectors_JoinedAtUtc");
            entity.Property(e => e.UpdatedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.Person).WithOne(p => p.Collector)
                .HasForeignKey<Collector>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collectors_People");
        });

        modelBuilder.Entity<ContactVerificationChallenge>(entity =>
        {
            entity.HasIndex(e => e.PersonId, "IX_ContactVerificationChallenges_PersonId");

            entity.Property(e => e.ContactType).HasMaxLength(20);
            entity.Property(e => e.ContactValue).HasMaxLength(254);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ContactVerificationChallenges_CreatedAtUtc");
            entity.Property(e => e.ExpiresAtUtc).HasPrecision(0);
            entity.Property(e => e.MaxAttempts).HasDefaultValue(5, "DF_ContactVerificationChallenges_MaxAttempts");
            entity.Property(e => e.Otphash)
                .HasMaxLength(500)
                .HasColumnName("OTPHash");
            entity.Property(e => e.Purpose).HasMaxLength(30);
            entity.Property(e => e.VerifiedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.Person).WithMany(p => p.ContactVerificationChallenges)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactVerificationChallenges_People");
        });

        modelBuilder.Entity<DeviceRegistration>(entity =>
        {
            entity.HasIndex(e => e.AppUserId, "IX_DeviceRegistrations_AppUserId");

            entity.HasIndex(e => e.PushToken, "UX_DeviceRegistrations_PushToken").IsUnique();

            entity.Property(e => e.DeviceName).HasMaxLength(150);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_DeviceRegistrations_IsActive");
            entity.Property(e => e.LastSeenAtUtc).HasPrecision(0);
            entity.Property(e => e.Platform).HasMaxLength(30);
            entity.Property(e => e.PushToken).HasMaxLength(2000);
            entity.Property(e => e.RegisteredAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_DeviceRegistrations_RegisteredAtUtc");

            entity.HasOne(d => d.AppUser).WithMany(p => p.DeviceRegistrations)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeviceRegistrations_AppUsers");
        });

        modelBuilder.Entity<Farmer>(entity =>
        {
            entity.HasIndex(e => e.FarmerCode, "UQ_Farmers_FarmerCode").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ_Farmers_PersonId").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Farmers_CreatedAtUtc");
            entity.Property(e => e.FarmerCode).HasMaxLength(30);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Farmers_IsActive");
            entity.Property(e => e.JoinedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Farmers_JoinedAtUtc");
            entity.Property(e => e.UpdatedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.CreatedByAppUser).WithMany(p => p.Farmers)
                .HasForeignKey(d => d.CreatedByAppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Farmers_CreatedByAppUsers");

            entity.HasOne(d => d.Person).WithOne(p => p.Farmer)
                .HasForeignKey<Farmer>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Farmers_People");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasIndex(e => e.EmailAddress, "UX_People_EmailAddress")
                .IsUnique()
                .HasFilter("([EmailAddress] IS NOT NULL)");

            entity.HasIndex(e => e.MobileNumber, "UX_People_MobileNumber")
                .IsUnique()
                .HasFilter("([MobileNumber] IS NOT NULL)");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_People_CreatedAtUtc");
            entity.Property(e => e.EmailAddress).HasMaxLength(254);
            entity.Property(e => e.EmailVerifiedAtUtc).HasPrecision(0);
            entity.Property(e => e.FullName).HasMaxLength(150);
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.MobileVerifiedAtUtc).HasPrecision(0);
            entity.Property(e => e.ProfilePhotoUrl).HasMaxLength(500);
            entity.Property(e => e.UpdatedAtUtc).HasPrecision(0);
        });

        modelBuilder.Entity<PersonAddress>(entity =>
        {
            entity.HasIndex(e => e.PersonId, "IX_PersonAddresses_PersonId");

            entity.Property(e => e.AddressLine1).HasMaxLength(200);
            entity.Property(e => e.AddressLine2).HasMaxLength(200);
            entity.Property(e => e.AddressType).HasMaxLength(30);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("IN", "DF_PersonAddresses_CountryCode");
            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_PersonAddresses_CreatedAtUtc");
            entity.Property(e => e.Landmark).HasMaxLength(150);
            entity.Property(e => e.MobileNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(15);
            entity.Property(e => e.RecipientName).HasMaxLength(150);
            entity.Property(e => e.State).HasMaxLength(100);
            entity.Property(e => e.UpdatedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.Person).WithMany(p => p.PersonAddresses)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PersonAddresses_People");
        });

        modelBuilder.Entity<ProductCustomer>(entity =>
        {
            entity.HasIndex(e => e.CustomerCode, "UQ_ProductCustomers_CustomerCode").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ_ProductCustomers_PersonId").IsUnique();

            entity.Property(e => e.CustomerCode).HasMaxLength(30);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_ProductCustomers_IsActive");
            entity.Property(e => e.RegisteredAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ProductCustomers_RegisteredAtUtc");

            entity.HasOne(d => d.Person).WithOne(p => p.ProductCustomer)
                .HasForeignKey<ProductCustomer>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductCustomers_People");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleName, "UQ_Roles_RoleName").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.HasIndex(e => e.AppUserId, "IX_UserSessions_AppUserId");

            entity.HasIndex(e => e.RefreshTokenHash, "UX_UserSessions_RefreshTokenHash").IsUnique();

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UserSessions_CreatedAtUtc");
            entity.Property(e => e.DeviceName).HasMaxLength(150);
            entity.Property(e => e.ExpiresAtUtc).HasPrecision(0);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(45)
                .HasColumnName("IPAddress");
            entity.Property(e => e.LastHeartbeatAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UserSessions_LastHeartbeatAtUtc");
            entity.Property(e => e.Platform).HasMaxLength(30);
            entity.Property(e => e.RefreshTokenHash).HasMaxLength(32);
            entity.Property(e => e.RevokedAtUtc).HasPrecision(0);

            entity.HasOne(d => d.AppUser).WithMany(p => p.UserSessions)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserSessions_AppUsers");
        });


        modelBuilder.Entity<FarmerCollectorAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId);

            entity.ToTable("FarmerCollectorAssignments");

            // Shift column configuration
            entity.Property(e => e.Shift)
                .HasMaxLength(20);

            // Default values
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.AssignedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");

            // Unique active assignment per farmer and shift
            entity.HasIndex(
                e => new { e.FarmerId, e.Shift },
                "UX_FarmerCollectorAssignments_Farmer_Shift")
                .IsUnique()
                .HasFilter("([IsActive]=(1))");

            // Farmer relationship
            entity.HasOne(e => e.Farmer)
                .WithMany()
                .HasForeignKey(e => e.FarmerId)
                .OnDelete(DeleteBehavior.NoAction);

            // Collector relationship
            entity.HasOne(e => e.Collector)
                .WithMany()
                .HasForeignKey(e => e.CollectorId)
                .OnDelete(DeleteBehavior.NoAction);

            // Admin or Collector who created the assignment
            entity.HasOne(e => e.AssignedByAppUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedByAppUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });


        modelBuilder.Entity<MilkCollection>(entity =>
        {
            entity.ToTable("MilkCollections");

            // Primary key
            entity.HasKey(e => e.MilkCollectionId);

            // Shift
            entity.Property(e => e.Shift)
                .HasMaxLength(20)
                .IsRequired();

            // Collection date
            entity.Property(e => e.CollectionDate)
                .HasColumnType("date");

            // Milk quantity
            entity.Property(e => e.Liters)
                .HasPrecision(8, 2);

            // Milk quality parameters
            entity.Property(e => e.FatPercent)
                .HasPrecision(5, 2);

            entity.Property(e => e.SNFPercent)
                .HasPrecision(5, 2);

            entity.Property(e => e.CLR)
                .HasPrecision(6, 2);

            entity.Property(e => e.MilkDensityGPerMl)
                .HasPrecision(7, 4);

            entity.Property(e => e.ProteinPercent)
                .HasPrecision(5, 2);

            entity.Property(e => e.LactosePercent)
                .HasPrecision(5, 2);

            entity.Property(e => e.AddedWaterPercent)
                .HasPrecision(5, 2);

            entity.Property(e => e.MilkTemperatureCelsius)
                .HasPrecision(5, 2);

            // Server-generated timestamps
            entity.Property(e => e.CollectedAtUtc)
                .HasPrecision(0)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(e => e.UpdatedAtUtc)
                .HasPrecision(3);

            // Collector editing duration at creation
            entity.Property(e => e.CollectorEditWindowMinutesAtCreation);

            // Collector editing deadline
            entity.Property(e => e.CollectorEditExpiresAtUtc)
                .HasPrecision(3);

            // Prevent duplicate entries
            entity.HasIndex(
                e => new { e.FarmerId, e.CollectionDate, e.Shift },
                "UX_MilkCollections_Farmer_Date_Shift")
                .IsUnique();

            // Farmer relationship
            entity.HasOne(e => e.Farmer)
                .WithMany()
                .HasForeignKey(e => e.FarmerId)
                .OnDelete(DeleteBehavior.NoAction);

            // Collector relationship
            entity.HasOne(e => e.Collector)
                .WithMany()
                .HasForeignKey(e => e.CollectorId)
                .OnDelete(DeleteBehavior.NoAction);

            // Created by relationship
            entity.HasOne(e => e.CreatedByAppUser)
                .WithMany()
                .HasForeignKey(e => e.CreatedByAppUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Updated by relationship
            entity.HasOne(e => e.UpdatedByAppUser)
                .WithMany()
                .HasForeignKey(e => e.UpdatedByAppUserId)
                .OnDelete(DeleteBehavior.NoAction);

        });



        modelBuilder.Entity<ApplicationSetting>(entity =>
        {
            entity.ToTable("ApplicationSettings");

            entity.HasKey(e => e.SettingId);

            entity.HasIndex(e => e.SettingKey)
                .IsUnique()
                .HasDatabaseName("UQ_ApplicationSettings_SettingKey");

            entity.Property(e => e.SettingKey)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.SettingValue)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(e => e.DataType)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Category)
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(e => e.DisplayName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.Description)
                .HasMaxLength(500);

            entity.Property(e => e.IsEditable)
                .HasDefaultValue(true);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.Property(e => e.UpdatedAtUtc)
                .HasPrecision(3);

            // SQL Server ROWVERSION concurrency handling
            entity.Property(e => e.RowVersion)
                .IsRowVersion();

            // Admin who last updated this setting
            entity.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(e => e.UpdatedByAppUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });


        modelBuilder.Entity<ApplicationSettingHistory>(entity =>
        {
            entity.ToTable("ApplicationSettingHistory");

            entity.HasKey(e => e.SettingHistoryId);

            entity.Property(e => e.SettingKey)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.OldValue)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(e => e.NewValue)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            entity.Property(e => e.ChangeReason)
                .HasMaxLength(500);

            entity.Property(e => e.ChangedAtUtc)
                .HasPrecision(3)
                .HasDefaultValueSql("SYSUTCDATETIME()");

            // Index for settings history lookup
            entity.HasIndex(e => new
            {
                e.SettingId,
                e.ChangedAtUtc
            })
            .HasDatabaseName(
                "IX_ApplicationSettingHistory_SettingId_ChangedAtUtc");

            entity.HasIndex(e => e.ChangedByAppUserId)
                .HasDatabaseName(
                    "IX_ApplicationSettingHistory_ChangedByAppUserId");

            // ApplicationSetting relationship
            entity.HasOne(e => e.Setting)
                .WithMany(s => s.SettingHistory)
                .HasForeignKey(e => e.SettingId)
                .OnDelete(DeleteBehavior.NoAction);

            // Admin relationship
            entity.HasOne(e => e.ChangedByAppUser)
                .WithMany()
                .HasForeignKey(e => e.ChangedByAppUserId)
                .OnDelete(DeleteBehavior.NoAction);
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
