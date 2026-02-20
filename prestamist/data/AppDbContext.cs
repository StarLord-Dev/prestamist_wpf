using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using prestamist.data.models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prestamist.data
{
    class AppDbContext : DbContext
    {

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
        public DbSet<Installment> Installments => Set<Installment>();
        public DbSet<InstallmentHistory> InstallmentHistories => Set<InstallmentHistory>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<LoanHistory> LoansHistory => Set<LoanHistory>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<PaymentInstallment> PaymentInstallments => Set<PaymentInstallment>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine( AppDomain.CurrentDomain.BaseDirectory,"prestamist.db");

            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PaymentInstallment>()
                .HasKey(pi => new { pi.PaymentId, pi.InstallmentId });

            modelBuilder.Entity<Loan>()
                .HasIndex(l => l.Ticket)
                .IsUnique();

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.Ticket)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Document)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Name);

            modelBuilder.Entity<ExchangeRate>()
                .HasIndex(er => new { er.FromCurrency, er.ToCurrency })
                .IsUnique();

        }

    }
}
