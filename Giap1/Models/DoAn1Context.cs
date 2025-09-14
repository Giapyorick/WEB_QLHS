using System;
using System.Collections.Generic;
using Giap1.Areas.Admin.Models;
using Giap1.Areas.User.Models;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Models;

public partial class DoAn1Context : DbContext
{
    public DoAn1Context()
    {
    }

    public DoAn1Context(DbContextOptions<DoAn1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<TblClass> TblClasses { get; set; }

    public virtual DbSet<TblGrade> TblGrades { get; set; }

    public virtual DbSet<TblMenu> TblMenus { get; set; }

    public virtual DbSet<TblParent> TblParents { get; set; }

    public virtual DbSet<TblProgress> TblProgresses { get; set; }

    public virtual DbSet<TblReport> TblReports { get; set; }

    public virtual DbSet<TblStudent> TblStudents { get; set; }

    public virtual DbSet<TblSubject> TblSubjects { get; set; }

    public virtual DbSet<TblTeacher> TblTeachers { get; set; }

    public virtual DbSet<TblIndex1> TblIndex1s { get; set; }

    public virtual DbSet<TblIndex2> TblIndex2s { get; set; }

    public virtual DbSet<TblNews> TblNews { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }
    
    public virtual DbSet<tblAdminMenu> TblAdminMenus { get; set; }

    public virtual DbSet<tblAdminUser> TblAdminUsers { get; set; }

    public virtual DbSet<tblSUser> TblSUsers { get; set; }
    public virtual DbSet<TblTimeTable> TblTimeTables { get; set; }

  

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-9TBUNRN;Initial Catalog=DoAn1;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblClass>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__tblClass__CB1927A06122F377");

            entity.ToTable("tblClasses");

            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.ClassName).HasMaxLength(50);
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.Teacher).WithMany(p => p.TblClasses)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK__tblClasse__Teach__3B75D760");
        });

        modelBuilder.Entity<TblGrade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__tblGrade__54F87A376294A88C");

            entity.ToTable("tblGrades");

            entity.Property(e => e.GradeId).HasColumnName("GradeID");
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.Term).HasMaxLength(10);

            entity.HasOne(d => d.Student).WithMany(p => p.TblGrades)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__tblGrades__Stude__440B1D61");

            entity.HasOne(d => d.Subject).WithMany(p => p.TblGrades)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__tblGrades__Subje__44FF419A");
        });

        modelBuilder.Entity<TblMenu>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__tblMenu__C99ED250CCC40F4D");

            entity.ToTable("tblMenu");

            entity.Property(e => e.MenuId).HasColumnName("MenuID");
            entity.Property(e => e.ActionName).HasMaxLength(20);
            entity.Property(e => e.ControllerName).HasMaxLength(50);
            entity.Property(e => e.Link).HasMaxLength(50);
            entity.Property(e => e.MenuName).HasMaxLength(20);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
        });

        modelBuilder.Entity<TblParent>(entity =>
        {
            entity.HasKey(e => e.ParentId).HasName("PK__tblParen__D339510F9456BBB9");

            entity.ToTable("tblParents");

            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.Addresss).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.ImgParent).HasMaxLength(50);
            entity.Property(e => e.ParentName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(15);
        });

        modelBuilder.Entity<TblProgress>(entity =>
        {
            entity.HasKey(e => e.ProgressId).HasName("PK__tblProgr__BAE29C85CA9E92D6");

            entity.ToTable("tblProgress");

            entity.Property(e => e.ProgressId).HasColumnName("ProgressID");
            entity.Property(e => e.Remarks).HasMaxLength(250);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");

            entity.HasOne(d => d.Student).WithMany(p => p.TblProgresses)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__tblProgre__Stude__4AB81AF0");

            entity.HasOne(d => d.Subject).WithMany(p => p.TblProgresses)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__tblProgre__Subje__4BAC3F29");
        });

        modelBuilder.Entity<TblReport>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__tblRepor__D5BD48E52F6192DF");

            entity.ToTable("tblReports");

            entity.Property(e => e.ReportId).HasColumnName("ReportID");
            entity.Property(e => e.Content).HasMaxLength(250);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

            entity.HasOne(d => d.Student).WithMany(p => p.TblReports)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__tblReport__Stude__47DBAE45");
        });

        modelBuilder.Entity<TblStudent>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__tblStude__32C52A793226E243");

            entity.ToTable("tblStudents");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.Addresss).HasMaxLength(255);
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.ImgStudent).HasMaxLength(50);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");
            entity.Property(e => e.ParentPhoneNumber).HasMaxLength(15);
            entity.Property(e => e.StudentName).HasMaxLength(50);

            entity.HasOne(d => d.Class).WithMany(p => p.TblStudents)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK__tblStuden__Class__3F466844");

            entity.HasOne(d => d.Parent).WithMany(p => p.TblStudents)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK__tblStuden__Paren__3E52440B");
        });

        modelBuilder.Entity<TblSubject>(entity =>
        {
            entity.HasKey(e => e.SubjectId).HasName("PK__tblSubje__AC1BA388D32DA41A");

            entity.ToTable("tblSubjects");

            entity.Property(e => e.SubjectId).HasColumnName("SubjectID");
            entity.Property(e => e.SubjectName).HasMaxLength(50);
        });

        modelBuilder.Entity<TblTeacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__tblTeach__EDF2594487ECBEF3");

            entity.ToTable("tblTeacher");

            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.Descriptions).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.ImgTeacher).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(15);
            entity.Property(e => e.Position).HasMaxLength(20);
            entity.Property(e => e.Sex).HasMaxLength(20);
            entity.Property(e => e.TeacherName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
