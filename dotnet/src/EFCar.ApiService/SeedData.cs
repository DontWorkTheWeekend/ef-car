using EFCar.Data.Db;
using EFCar.Data.Enums;
using EFCar.Data.Models.Part;
using EFCar.Data.Models.Vehicle;

namespace EFCar.ApiService;

public static class SeedData
{
    public static void AddSeedData(AppDb db)
    {
        // 1966 Pontiac GTO (Fast and Furious)
        var pontiacMake = new VehicleMakeModel
        {
            Name = "Pontiac",
            Country = Country.UnitedStates
        };
        db.VehicleMakes.Add(pontiacMake);

        var gtoModel = new VehicleModelModel
        {
            Name = "GTO",
            VehicleMake = pontiacMake
        };
        db.VehicleModels.Add(gtoModel);

        var gtoGen1966 = new VehicleGenerationModel
        {
            GenerationNumber = 2,
            StartYear = 1966,
            EndYear = 1967,
            VehicleModel = gtoModel
        };
        db.VehicleGenerations.Add(gtoGen1966);

        var gto389Engine = new EngineModel
        {
            Name = "389 Tri-Power V8",
            Description = "389 cubic inch V8 with Tri-Power carburetion",
            Cylinders = 8,
            DisplacementLiters = 6.4m,
            Horsepower = 335
        };
        db.Parts.Add(gto389Engine);

        var gto4SpeedTrans = new TransmissionModel
        {
            Name = "4-Speed Manual",
            Description = "Muncie 4-speed manual transmission",
            Type = TransmissionType.Manual,
            Gears = 4
        };
        db.Parts.Add(gto4SpeedTrans);

        gtoGen1966.Parts.Add(gto389Engine);
        gtoGen1966.Parts.Add(gto4SpeedTrans);

        // 2014 Mercedes-Benz G63 AMG 6x6
        var mercedesMake = new VehicleMakeModel
        {
            Name = "Mercedes-Benz",
            Country = Country.Germany
        };
        db.VehicleMakes.Add(mercedesMake);

        var g63Model = new VehicleModelModel
        {
            Name = "G63 AMG 6x6",
            VehicleMake = mercedesMake
        };
        db.VehicleModels.Add(g63Model);

        var g63Gen2014 = new VehicleGenerationModel
        {
            GenerationNumber = 1,
            StartYear = 2013,
            EndYear = 2015,
            VehicleModel = g63Model
        };
        db.VehicleGenerations.Add(g63Gen2014);

        var g63Engine = new EngineModel
        {
            Name = "M157 5.5L V8 Biturbo",
            Description = "AMG 5.5L twin-turbocharged V8",
            Cylinders = 8,
            DisplacementLiters = 5.5m,
            Horsepower = 536,
            TorqueFtLbs = 560
        };
        db.Parts.Add(g63Engine);

        var g637SpeedTrans = new TransmissionModel
        {
            Name = "7G-Tronic Plus",
            Description = "Mercedes-Benz 7-speed automatic transmission",
            Type = TransmissionType.Automatic,
            Gears = 7
        };
        db.Parts.Add(g637SpeedTrans);

        g63Gen2014.Parts.Add(g63Engine);
        g63Gen2014.Parts.Add(g637SpeedTrans);

        // 2023 Honda Odyssey
        var hondaMake = new VehicleMakeModel
        {
            Name = "Honda",
            Country = Country.Japan
        };
        db.VehicleMakes.Add(hondaMake);

        var odysseyModel = new VehicleModelModel
        {
            Name = "Odyssey",
            VehicleMake = hondaMake
        };
        db.VehicleModels.Add(odysseyModel);

        var odysseyGen2023 = new VehicleGenerationModel
        {
            GenerationNumber = 5,
            StartYear = 2018,
            EndYear = 2024,
            VehicleModel = odysseyModel
        };
        db.VehicleGenerations.Add(odysseyGen2023);

        var odysseyEngine = new EngineModel
        {
            Name = "J35Y6 3.5L V6",
            Description = "Honda 3.5L SOHC i-VTEC V6",
            Cylinders = 6,
            DisplacementLiters = 3.5m,
            Horsepower = 280
        };
        db.Parts.Add(odysseyEngine);

        var odyssey10SpeedTrans = new TransmissionModel
        {
            Name = "10-Speed Automatic",
            Description = "Honda 10-speed automatic transmission",
            Type = TransmissionType.Automatic,
            Gears = 10
        };
        db.Parts.Add(odyssey10SpeedTrans);

        odysseyGen2023.Parts.Add(odysseyEngine);
        odysseyGen2023.Parts.Add(odyssey10SpeedTrans);

        db.SaveChanges();
    }
}