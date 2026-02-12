using System;
using System.Collections.Generic;
using Lab2school.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2school.Data;

public partial class Lab2schoolDbContext : DbContext
{
    public Lab2schoolDbContext()
    {
    }

    public Lab2schoolDbContext(DbContextOptions<Lab2schoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Betyg> Betygs { get; set; }

    public virtual DbSet<Klass> Klasses { get; set; }

    public virtual DbSet<Kurs> Kurs { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=RIQUELME;Database=Lab2SchoolDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Betyg>(entity =>
        {
            entity.HasKey(e => e.BetygId).HasName("PK__Betyg__E90ED0482B085201");

            entity.ToTable("Betyg");

            entity.Property(e => e.BetygId).HasColumnName("BetygID");
            entity.Property(e => e.Betygsvärde)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.KursId).HasColumnName("KursID");
            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.KursId)
                .HasConstraintName("FK__Betyg__KursID__4222D4EF");

            entity.HasOne(d => d.Personal).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.PersonalId)
                .HasConstraintName("FK__Betyg__PersonalI__4316F928");

            entity.HasOne(d => d.Student).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__Betyg__StudentID__412EB0B6");
        });

        modelBuilder.Entity<Klass>(entity =>
        {
            entity.HasKey(e => e.KlassId).HasName("PK__Klass__CF47A60D03DE6C45");

            entity.ToTable("Klass");

            entity.Property(e => e.KlassId).HasColumnName("KlassID");
            entity.Property(e => e.AnsvarigLärareId).HasColumnName("AnsvarigLärareID");
            entity.Property(e => e.Klassnamn)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.AnsvarigLärare).WithMany(p => p.Klasses)
                .HasForeignKey(d => d.AnsvarigLärareId)
                .HasConstraintName("FK__Klass__AnsvarigL__3B75D760");
        });

        modelBuilder.Entity<Kurs>(entity =>
        {
            entity.HasKey(e => e.KursId).HasName("PK__Kurs__BCCFFF3BD42501A5");

            entity.Property(e => e.KursId).HasColumnName("KursID");
            entity.Property(e => e.Aktiv).HasDefaultValue(true);
            entity.Property(e => e.Kursnamn)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__283437138E1ABF04");

            entity.ToTable("Personal");

            entity.Property(e => e.PersonalId).HasColumnName("PersonalID");
            entity.Property(e => e.Befattning)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Efternamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Förnamn)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52A7914A1334F");

            entity.ToTable("Student");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Efternamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Förnamn)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.KlassId).HasColumnName("KlassID");
            entity.Property(e => e.Personnummer)
                .HasMaxLength(13)
                .IsUnicode(false);

            entity.HasOne(d => d.Klass).WithMany(p => p.Students)
                .HasForeignKey(d => d.KlassId)
                .HasConstraintName("FK__Student__KlassID__3E52440B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
