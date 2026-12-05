using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SCMS.WenAPI.KienTH.Models;

public partial class FitnessCenterKienThse193042dbContext : DbContext
{
    public FitnessCenterKienThse193042dbContext()
    {
    }

    public FitnessCenterKienThse193042dbContext(DbContextOptions<FitnessCenterKienThse193042dbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MemberSubscriptionKienThse193042> MemberSubscriptionKienThse193042s { get; set; }

    public virtual DbSet<MembershipPackageKienThse193042> MembershipPackageKienThse193042s { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    //public static string GetConnectionString(string connectionStringName)
    //{
    //    var config = new ConfigurationBuilder()
    //        .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    //        .AddJsonFile("appsettings.json")
    //        .Build();

    //    string connectionString = config.GetConnectionString(connectionStringName);
    //    return connectionString;
    //}

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer(GetConnectionString("DefaultConnection")).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

    //    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=FitnessCenterKienTHSE193042DB;Persist Security Info=True;User ID=sa;Password=12345;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MemberSubscriptionKienThse193042>(entity =>
        {
            entity.ToTable("MemberSubscriptionKienTHSE193042");

            entity.Property(e => e.MemberSubscriptionKienThse193042id).HasColumnName("MemberSubscriptionKienTHSE193042Id");
            entity.Property(e => e.BenefitInfo).HasMaxLength(500);
            entity.Property(e => e.ImageUrl).HasMaxLength(1000);
            entity.Property(e => e.MemberName).HasMaxLength(250);
            entity.Property(e => e.MembershipPackageKienThse193042id).HasColumnName("MembershipPackageKienTHSE193042Id");
            entity.Property(e => e.PackageType).HasMaxLength(150);
            entity.Property(e => e.PricePaid).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.RegisteredDate).HasColumnType("datetime");
            entity.Property(e => e.SubscriptionCode).HasMaxLength(100);
            entity.Property(e => e.TrainingGoal).HasMaxLength(100);
            entity.Property(e => e.UpdateAt).HasColumnType("datetime");

            entity.HasOne(d => d.MembershipPackageKienThse193042).WithMany(p => p.MemberSubscriptionKienThse193042s)
                .HasForeignKey(d => d.MembershipPackageKienThse193042id)
                .HasConstraintName("FK_MemberSubscriptionKienTHSE193042_MembershipPackageKienTHSE193042");
        });

        modelBuilder.Entity<MembershipPackageKienThse193042>(entity =>
        {
            entity.ToTable("MembershipPackageKienTHSE193042");

            entity.Property(e => e.MembershipPackageKienThse193042id).HasColumnName("MembershipPackageKienTHSE193042Id");
            entity.Property(e => e.PackageName).HasMaxLength(250);
            entity.Property(e => e.PublishDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("UserAccount", "System");

            entity.Property(e => e.UserAccountId).HasColumnName("UserAccountID");
            entity.Property(e => e.ApplicationCode).HasMaxLength(50);
            entity.Property(e => e.CreatedBy).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.ModifiedBy).HasMaxLength(50);
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.RequestCode).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
