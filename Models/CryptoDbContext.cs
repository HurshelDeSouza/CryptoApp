using System;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Para ConfigurationBuilder
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;


namespace CryptoApp.Models;

public partial class CryptoDbContext : DbContext
{
    public CryptoDbContext()
    {
    }

    public CryptoDbContext(DbContextOptions<CryptoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerBen> CustomerBens { get; set; }

    public virtual DbSet<CustomerPic> CustomerPics { get; set; }

    public virtual DbSet<CustomerQrecovery> CustomerQrecoveries { get; set; }

    public virtual DbSet<CustomerQuestion> CustomerQuestions { get; set; }

    public virtual DbSet<CustomerWithdrawalsWallet> CustomerWithdrawalsWallets { get; set; }

    public virtual DbSet<Estado> Estados { get; set; }

    public virtual DbSet<Paise> Paises { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 0))
            );
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        }
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.IdCustomer).HasName("PRIMARY");

            entity.ToTable("customer");

            entity.HasIndex(e => e.Email, "email").IsUnique();

            entity.HasIndex(e => e.IdParent, "id_parent");

            entity.HasIndex(e => new { e.Email, e.PasswdLogin }, "login").IsUnique();

            entity.HasIndex(e => e.Phone, "phone").IsUnique();

            entity.HasIndex(e => new { e.AcceptPromoEmail, e.Active }, "promo");

            entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
            entity.Property(e => e.AcceptPromoEmail)
                .HasDefaultValueSql("'0'")
                .HasColumnName("accept_promo_email");
            entity.Property(e => e.Active)
                .HasDefaultValueSql("'1'")
                .HasColumnName("active");
            entity.Property(e => e.ApellidoMaterno)
                .HasMaxLength(45)
                .HasColumnName("apellido_materno");
            entity.Property(e => e.ApellidoPaterno)
                .HasMaxLength(45)
                .HasColumnName("apellido_paterno");
            entity.Property(e => e.Arrival)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("arrival");
            entity.Property(e => e.City)
                .HasMaxLength(45)
                .HasColumnName("city");
            entity.Property(e => e.ClPais).HasColumnName("cl_pais");
            entity.Property(e => e.Email)
                .HasMaxLength(70)
                .HasColumnName("email");
            entity.Property(e => e.EmailValidated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("email_validated");
            entity.Property(e => e.FailedLoginAttempts)
                .HasDefaultValueSql("'0'")
                .HasColumnName("failed_login_attempts");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(e => e.IdEstado).HasColumnName("id_estado");
            entity.Property(e => e.IdParent).HasColumnName("id_parent");
            entity.Property(e => e.LockedUp)
                .HasColumnType("datetime")
                .HasColumnName("locked_up");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasColumnName("nombre");
            entity.Property(e => e.PasswdLogin).HasColumnName("passwd_login");
            entity.Property(e => e.PasswdWithdrawal)
                .HasMaxLength(255)
                .HasColumnName("passwd_withdrawal");
            entity.Property(e => e.Phone)
                .HasMaxLength(45)
                .HasColumnName("phone");
            entity.Property(e => e.DocsValidated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("docs_validated");
        });

        modelBuilder.Entity<CustomerBen>(entity =>
        {
            entity.HasKey(e => e.IdCb).HasName("PRIMARY");

            entity.ToTable("customer_ben");

            entity.HasIndex(e => e.IdCustomer, "id_customer");

            entity.Property(e => e.IdCb).HasColumnName("id_cb");
            entity.Property(e => e.ApeMat)
                .HasMaxLength(45)
                .HasColumnName("ape_mat");
            entity.Property(e => e.ApePat)
                .HasMaxLength(45)
                .HasColumnName("ape_pat");
            entity.Property(e => e.IdCustomer)
                .HasMaxLength(45)
                .HasColumnName("id_customer");
            entity.Property(e => e.Nombre)
                .HasMaxLength(45)
                .HasColumnName("nombre");
            entity.Property(e => e.Porce)
                .HasPrecision(5, 2)
                .HasColumnName("porce");
            entity.Property(e => e.Relacion)
                .HasMaxLength(45)
                .HasColumnName("relacion");
            entity.Property(e => e.Tel)
                .HasMaxLength(45)
                .HasColumnName("tel");
        });

        modelBuilder.Entity<CustomerPic>(entity =>
        {
            entity.HasKey(e => e.IdcustomerPic).HasName("PRIMARY");

            entity.ToTable("customer_pic");

            entity.HasIndex(e => e.IdCustomer, "id_customer");

            entity.Property(e => e.IdcustomerPic).HasColumnName("idcustomer_pic");
            entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
            entity.Property(e => e.PictureBack)
                .HasColumnType("mediumblob")
                .HasColumnName("picture_back");
            entity.Property(e => e.PictureFront)
                .HasColumnType("mediumblob")
                .HasColumnName("picture_front");
            entity.Property(e => e.Type)
                .HasMaxLength(45)
                .HasColumnName("type");
        });

        modelBuilder.Entity<CustomerQrecovery>(entity =>
        {
            entity.HasKey(e => e.IdCustomerQrecovery).HasName("PRIMARY");

            entity
                .ToTable("customer_qrecovery")
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.Property(e => e.IdCustomerQrecovery).HasColumnName("id_customer_qrecovery");
            entity.Property(e => e.Question)
                .HasMaxLength(255)
                .HasColumnName("question");
        });

        modelBuilder.Entity<CustomerQuestion>(entity =>
        {
            entity.HasKey(e => e.IdCustomerQuestions).HasName("PRIMARY");

            entity
                .ToTable("customer_questions")
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.IdCustomer, "id_customer");

            entity.HasIndex(e => e.IdQuestion, "id_question");

            entity.Property(e => e.IdCustomerQuestions).HasColumnName("id_customer_questions");
            entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
            entity.Property(e => e.IdQuestion).HasColumnName("id_question");
            entity.Property(e => e.Order).HasColumnName("order");
            entity.Property(e => e.Response)
                .HasMaxLength(255)
                .HasColumnName("response");

            entity.HasOne(d => d.IdCustomerNavigation).WithMany(p => p.CustomerQuestions)
                .HasForeignKey(d => d.IdCustomer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_questions_ibfk_1");

            entity.HasOne(d => d.IdQuestionNavigation).WithMany(p => p.CustomerQuestions)
                .HasForeignKey(d => d.IdQuestion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_questions_ibfk_2");
        });

        modelBuilder.Entity<CustomerWithdrawalsWallet>(entity =>
        {
            entity.HasKey(e => e.IdcustomerWithdrawalsWallet).HasName("PRIMARY");

            entity.ToTable("customer_withdrawals_wallet");

            entity.HasIndex(e => e.IdCustomer, "id_customer");

            entity.Property(e => e.IdcustomerWithdrawalsWallet).HasColumnName("idcustomer_withdrawals_wallet");
            entity.Property(e => e.IdCustomer).HasColumnName("id_customer");
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasKey(e => e.IdEstados).HasName("PRIMARY");

            entity
                .ToTable("estados")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.CountryCode, "CountryCode");

            entity.Property(e => e.IdEstados).HasColumnName("id_estados");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .IsFixedLength();
            entity.Property(e => e.Estado1)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .IsFixedLength()
                .HasColumnName("Estado");
            entity.Property(e => e.IdErp).HasColumnName("id_erp");
            entity.Property(e => e.Lupdate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("lupdate");
        });

        modelBuilder.Entity<Paise>(entity =>
        {
            entity.HasKey(e => e.ClPais).HasName("PRIMARY");

            entity
                .ToTable("paises")
                .HasCharSet("utf8mb3")
                .UseCollation("utf8mb3_general_ci");

            entity.HasIndex(e => e.Pais, "PAIS");

            entity.Property(e => e.ClPais).HasColumnName("CL_PAIS");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(2)
                .HasDefaultValueSql("''")
                .IsFixedLength();
            entity.Property(e => e.Pais)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("PAIS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
