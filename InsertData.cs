using Microsoft.EntityFrameworkCore;
using System.Linq;

public static class InsertData
{
    public static void Seed(SoftwareDbContext context)
    {
        // =========================
        //  COMPUTER TABLE
        // =========================
        if (!context.Computers.Any())
        {
            context.Database.ExecuteSqlRaw(@"
INSERT INTO Computers VALUES ('B121','Bantam','48X','486DX');
INSERT INTO Computers VALUES ('B221','Bantam','48D','486DX2');
INSERT INTO Computers VALUES ('C007','Cody','D1','486DX');
INSERT INTO Computers VALUES ('M759','Lemmin','GRL','486SX');
");
        }

        // =========================
        //  EMPLOYEE TABLE
        // =========================
        if (!context.Employees.Any())
        {
            context.Database.ExecuteSqlRaw(@"
INSERT INTO Employees VALUES (123,'Melissa','Mendez','874-736-8752');
INSERT INTO Employees VALUES (124,'Ramon','Alvarez','121-234-5462');
INSERT INTO Employees VALUES (562,'Betty','Feinstein','871-653-6723');
INSERT INTO Employees VALUES (611,'Melissa','Dinh','296-363-6452');
INSERT INTO Employees VALUES (745,'Jonathan','Smith','312-653-8234');
INSERT INTO Employees VALUES (823,'Tina','Duarte','708-234-7723');
");
        }

        // =========================
        //  PC TABLE
        // =========================
        if (!context.PCs.Any())
        {
            context.Database.ExecuteSqlRaw(@"
INSERT INTO PCs VALUES (23556,'C007',123,'Accounting');
INSERT INTO PCs VALUES (32808,'M759',611,'Accounting');
INSERT INTO PCs VALUES (37691,'B121',124,'Sales');
INSERT INTO PCs VALUES (57772,'C007',562,'Info Systems');
INSERT INTO PCs VALUES (59836,'B221',124,'Home');
INSERT INTO PCs VALUES (63721,'M759',611,'Home');
INSERT INTO PCs VALUES (77740,'M759',562,'Home');
");
        }

        // =========================
        //  PACKAGE TABLE
        // =========================
        if (!context.Packages.Any())
        {
            context.Database.ExecuteSqlRaw(@"
INSERT INTO Packages VALUES ('AC01','Boise Accounting','3.00','Accounting',725.83);
INSERT INTO Packages VALUES ('DB32','Manta','1.50','Database',380.00);
INSERT INTO Packages VALUES ('DB33','Manta','2.10','Database',430.18);
INSERT INTO Packages VALUES ('SS11','Limitless View','5.30','Spreadsheet',271.95);
INSERT INTO Packages VALUES ('WP08','Words & More','2.00','Word Processing',185.00);
INSERT INTO Packages VALUES ('WP09','Freeware Processing','4.27','Word Processing',30.00);
");
        }

        // =========================
        //  SOFTWARE TABLE
        // =========================
        if (!context.Softwares.Any())
        {
            context.Database.ExecuteSqlRaw(@"
INSERT INTO Softwares VALUES ('AC01',32808,'2025-09-13',745.95);
INSERT INTO Softwares VALUES ('AC01',63721,'2025-04-02',867.56);
INSERT INTO Softwares VALUES ('DB32',32808,'2025-12-03',380.00);
INSERT INTO Softwares VALUES ('DB32',37691,'2025-06-15',380.00);
INSERT INTO Softwares VALUES ('DB33',57772,'2025-05-27',412.77);
INSERT INTO Softwares VALUES ('WP08',32808,'2024-01-12',185.00);
INSERT INTO Softwares VALUES ('WP08',37691,'2024-06-15',227.50);
INSERT INTO Softwares VALUES ('WP08',57772,'2023-05-27',170.24);
INSERT INTO Softwares VALUES ('WP09',59836,'2022-10-30',35.00);
INSERT INTO Softwares VALUES ('WP09',77740,'2024-05-27',35.00);
");
        }

        context.SaveChanges();
    }
}
