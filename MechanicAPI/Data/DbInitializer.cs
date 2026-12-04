using Mechanic.Shared.Enums;
using MechanicAPI.Data.Entities;
using MechanicAPI.Services;

namespace MechanicAPI.Data;

public static class DbInitializer
{
    public static void Seed(MechanicDbContext db)
    {
        if (db.Clients.Any())
        {
            return;
        }

        var clients = new List<Client>
        {
            new() { Name = "Teszt Elek", Address = "4025 Debrecen, Piac utca 12.", Email = "teszt.elek@example.com" },
            new() { Name = "Bekő Tóni", Address = "4032 Debrecen, Egyetem sugárút 45.", Email = "beko.toni@hahaha.com" },
            new() { Name = "Zu Hans", Address = "4028 Debrecen, Kassai út 26.", Email = "zu.hans@ernyo.com" }
        };

        db.Clients.AddRange(clients);
        db.SaveChanges();

        var works = new List<Work>
        {
            new()
            {
                ClientId = clients[0].Id,
                LicensePlate = "ABC-123",
                ProductionDate = 2018,
                WorkCategory = WorkCategories.Motor,
                ShortDescription = "Olajcsere és vezérműszíj ellenőrzés",
                Severity = 5,
                Progress = ProgressValues.FelvettMunka
            },
            new()
            {
                ClientId = clients[1].Id,
                LicensePlate = "DEF-456",
                ProductionDate = 2012,
                WorkCategory = WorkCategories.Fekberendezes,
                ShortDescription = "Első féktárcsa és fékbetét csere",
                Severity = 7,
                Progress = ProgressValues.ElvegzesAlatt
            },
            new()
            {
                ClientId = clients[2].Id,
                LicensePlate = "GHI-789",
                ProductionDate = 2004,
                WorkCategory = WorkCategories.Futomu,
                ShortDescription = "Lengéscsillapító csere és futómű beállítás",
                Severity = 8,
                Progress = ProgressValues.FelvettMunka
            },
            new()
            {
                ClientId = clients[0].Id,
                LicensePlate = "JKL-321",
                ProductionDate = 2022,
                WorkCategory = WorkCategories.Karosszeria,
                ShortDescription = "Bal első sárvédő horpadás javítása",
                Severity = 3,
                Progress = ProgressValues.Befejezett,
                RepairLog = "Sárvédő kiegyengetve, alapozva és újrafényezve."
            }
        };

        int activeCount = works.Count(w => w.Progress != ProgressValues.Befejezett);
        foreach (var work in works)
        {
            work.EstimatedHours = WorkHourCalculator.Calculate(
                work.WorkCategory,
                work.ProductionDate,
                work.Severity,
                activeCount);
        }

        db.Works.AddRange(works);
        db.SaveChanges();
    }
}