using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;

// =========================
//  MODELS (TABLE STRUCTURES)
// =========================

public class Computer
{
    [Key]
    public string CompID { get; set; }
    public string MFGName { get; set; }
    public string MFGModel { get; set; }
    public string ProcType { get; set; }

    public override string ToString() =>
        $"{CompID}  {MFGName}  {MFGModel}  {ProcType}";
}

public class Employee
{
    [Key]
    public int EmpNum { get; set; }
    public string EmpFirst { get; set; }
    public string EmpLast { get; set; }
    public string EmpPhone { get; set; }

    public override string ToString() =>
        $"{EmpNum}  {EmpFirst}  {EmpLast}  {EmpPhone}";
}

public class PC
{
    [Key]
    public int TagNum { get; set; }
    public string CompID { get; set; }
    public int EmpNum { get; set; }
    public string Location { get; set; }

    public override string ToString() =>
        $"{TagNum}  {CompID}  {EmpNum}  {Location}";
}

public class Package
{
    [Key]
    public string PackID { get; set; }
    public string PackName { get; set; }
    public string PackVer { get; set; }
    public string PackType { get; set; }
    public decimal PackCost { get; set; }

    public override string ToString() =>
        $"{PackID}  {PackName}  {PackVer}  {PackType}  {PackCost}";
}

public class Software
{
    public string PackID { get; set; }
    public int TagNum { get; set; }
    public string InstDate { get; set; }
    public decimal SoftCost { get; set; }

    public override string ToString() =>
        $"{PackID}  {TagNum}  {InstDate}  {SoftCost}";
}

// =========================
//  DATABASE CONTEXT
// =========================

public class SoftwareDbContext : DbContext
{
    public DbSet<Computer> Computers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<PC> PCs { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<Software> Softwares { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Computer_Software.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Composite key for Software table
        modelBuilder.Entity<Software>()
            .HasKey(s => new { s.PackID, s.TagNum });
    }
}

// =========================
//  PROGRAM
// =========================

class Program
{
    static void Main(string[] args)
    {
        using (var context = new SoftwareDbContext())
        {
            context.Database.Migrate();
            InsertData.Seed(context);

            Console.WriteLine("\n=== COMPUTER TABLE ===");
            PrintTable(context.Computers);

            Console.WriteLine("\n=== EMPLOYEE TABLE ===");
            PrintTable(context.Employees);

            Console.WriteLine("\n=== PC TABLE ===");
            PrintTable(context.PCs);

            Console.WriteLine("\n=== PACKAGE TABLE ===");
            PrintTable(context.Packages);

            Console.WriteLine("\n=== SOFTWARE TABLE ===");
            PrintTable(context.Softwares);
        }
    }

    static void PrintTable<T>(IQueryable<T> table)
    {
        foreach (var row in table)
            Console.WriteLine(row);
    }
}
