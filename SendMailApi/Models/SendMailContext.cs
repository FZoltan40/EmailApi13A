using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SendMailApi.Models;

public partial class SendMailContext : DbContext
{
    public SendMailContext(DbContextOptions<SendMailContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Email> Emails { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Email>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("emails", "SendMail");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Body)
                .HasColumnType("text")
                .HasColumnName("body");
            entity.Property(e => e.RegTime).HasColumnType("timestamp");
            entity.Property(e => e.Subject)
                .HasMaxLength(50)
                .HasColumnName("subject");
            entity.Property(e => e.ToEmail)
                .HasMaxLength(40)
                .HasColumnName("toEmail");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
