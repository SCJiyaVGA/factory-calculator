// Written by Claude for the tests (week 7, #32: every item is an object).
// Why this file: the old enum Item is gone, so a test can no longer write Item.IronOre.
// TestItems.IronOre is the same item as in recipes.json (id, name, type and group), made here by hand,
// so the compiler still finds a typo in a test. RecipesTests checks that this list and the file match.
// The items are in the same order as in recipes.json (dropdown order).
using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

namespace FactoryCalculator.Tests;

public static class TestItems
{
    // Iron
    public static Item IronOre { get; } = new(new Guid("ccc32a1d-6fef-4dd9-b862-562cc79f64c7"), "IronOre", ItemType.Solid, "Iron");
    public static Item IronIngot { get; } = new(new Guid("3a37248d-018d-4eb2-a12a-9a72b177443c"), "IronIngot", ItemType.Solid, "Iron");
    public static Item IronPlate { get; } = new(new Guid("58b23f3a-cf36-484e-abae-3618cf2f31bd"), "IronPlate", ItemType.Solid, "Iron");
    public static Item IronRod { get; } = new(new Guid("1a376542-0397-4384-887d-205fa359ed12"), "IronRod", ItemType.Solid, "Iron");
    public static Item Screw { get; } = new(new Guid("d011de7b-1935-415c-a65d-4669b801b251"), "Screw", ItemType.Solid, "Iron");
    public static Item IronRebar { get; } = new(new Guid("56e623c7-b68c-48ef-b78d-98b115c97a66"), "IronRebar", ItemType.Solid, "Iron");
    public static Item Rotor { get; } = new(new Guid("bd2ec3fd-c23a-46f1-bf12-8770ae173d11"), "Rotor", ItemType.Solid, "Iron");
    public static Item ReinforcedIronPlate { get; } = new(new Guid("9320f3a7-2135-4915-9e59-5ecd66d8aca8"), "ReinforcedIronPlate", ItemType.Solid, "Iron");
    public static Item ModularFrame { get; } = new(new Guid("be54b111-17a1-4973-bcb3-4967f791b284"), "ModularFrame", ItemType.Solid, "Iron");
    public static Item SmartPlating { get; } = new(new Guid("f016feec-6fec-438f-a1c6-300a6c100866"), "SmartPlating", ItemType.Solid, "Iron");
    // Copper
    public static Item CopperOre { get; } = new(new Guid("4178133d-6b2a-49d6-ba9c-fd0d8be9b8d0"), "CopperOre", ItemType.Solid, "Copper");
    public static Item CopperIngot { get; } = new(new Guid("c5171763-8783-41c6-84cb-3d1e461be64c"), "CopperIngot", ItemType.Solid, "Copper");
    public static Item Wire { get; } = new(new Guid("a44f1d6c-e891-47d4-a08f-7965017d1a1e"), "Wire", ItemType.Solid, "Copper");
    public static Item Cable { get; } = new(new Guid("c3606c69-2e45-494c-a108-e24e51585b18"), "Cable", ItemType.Solid, "Copper");
    public static Item CopperSheet { get; } = new(new Guid("74a8d324-2b9b-4508-8e6e-124f1174a979"), "CopperSheet", ItemType.Solid, "Copper");
    public static Item CopperPowder { get; } = new(new Guid("4b88bb4d-f79f-4dee-99f8-30d1d01173da"), "CopperPowder", ItemType.Solid, "Copper");
    // Caterium
    public static Item CateriumOre { get; } = new(new Guid("06babffb-9250-440b-b1c1-0ea4578b34bd"), "CateriumOre", ItemType.Solid, "Caterium");
    public static Item CateriumIngot { get; } = new(new Guid("0541cf87-3b19-42b6-910a-0efe6c0a6015"), "CateriumIngot", ItemType.Solid, "Caterium");
    public static Item Quickwire { get; } = new(new Guid("35e2cc69-2a54-47c2-b4e8-721970a2ea7d"), "Quickwire", ItemType.Solid, "Caterium");
    // Limestone
    public static Item Limestone { get; } = new(new Guid("da5391fd-4f7f-47b5-b324-5df7305b8d9d"), "Limestone", ItemType.Solid, "Limestone");
    public static Item Concrete { get; } = new(new Guid("a89f7567-d327-4a19-b3f6-dad89daef058"), "Concrete", ItemType.Solid, "Limestone");
    // Quartz
    public static Item RawQuartz { get; } = new(new Guid("4fed2ec5-e409-4855-8d6d-01849f752de7"), "RawQuartz", ItemType.Solid, "Quartz");
    public static Item QuartzCrystal { get; } = new(new Guid("61c969b2-5d5e-4286-9373-6c9a5ff1dd48"), "QuartzCrystal", ItemType.Solid, "Quartz");
    public static Item Silica { get; } = new(new Guid("583fa6cd-7985-4b76-b6c8-ce8ba821f801"), "Silica", ItemType.Solid, "Quartz");
    // Coal
    public static Item Coal { get; } = new(new Guid("0c2fe26b-59a5-4ff0-91b8-2a0882e37833"), "Coal", ItemType.Solid, "Coal");
    public static Item Diamonds { get; } = new(new Guid("960d3caa-da4c-4ac8-851c-b798415809b0"), "Diamonds", ItemType.Solid, "Coal");
    public static Item TimeCrystal { get; } = new(new Guid("0208ea94-ed5a-4da6-903a-1a3fe8cd27e6"), "TimeCrystal", ItemType.Solid, "Coal");
    // Sulfur
    public static Item Sulfur { get; } = new(new Guid("6d171c40-badd-44e5-a622-a1e2ad4144c8"), "Sulfur", ItemType.Solid, "Sulfur");
    // SAM
    public static Item Sam { get; } = new(new Guid("5d78a556-2efc-4eb8-b58a-c3b2d969ca7f"), "Sam", ItemType.Solid, "SAM");
    public static Item ReanimatedSam { get; } = new(new Guid("fcb0be23-ec53-42b6-926e-2ca9aaae66ee"), "ReanimatedSam", ItemType.Solid, "SAM");
    public static Item DarkMatterResidue { get; } = new(new Guid("29bc5e2a-057f-41ef-be1d-f813b1b2c8fd"), "DarkMatterResidue", ItemType.Fluid, "SAM");
    public static Item ExcitedPhotonicMatter { get; } = new(new Guid("276089bd-fe69-4e24-b30f-939a767248e1"), "ExcitedPhotonicMatter", ItemType.Fluid, "SAM");
    public static Item DarkMatterCrystal { get; } = new(new Guid("96263407-b6bd-471e-8d42-c387cfe7dfb8"), "DarkMatterCrystal", ItemType.Solid, "SAM");
    public static Item FicsiteIngot { get; } = new(new Guid("82a827a8-155c-4df2-ac96-c169aec0bbd5"), "FicsiteIngot", ItemType.Solid, "SAM");
    public static Item FicsiteTrigon { get; } = new(new Guid("07d99712-e336-4751-ac06-cdeca3b6f3c6"), "FicsiteTrigon", ItemType.Solid, "SAM");
    public static Item SAMFluctuator { get; } = new(new Guid("ef7afcf5-8a7b-46d3-bda7-148dda762064"), "SAMFluctuator", ItemType.Solid, "SAM");
    // Oil
    public static Item CrudeOil { get; } = new(new Guid("dfbd9238-2094-44cd-ab98-725550cfd925"), "CrudeOil", ItemType.Fluid, "Oil");
    public static Item Plastic { get; } = new(new Guid("a774754f-eb95-492d-a231-5fb4989efa8a"), "Plastic", ItemType.Solid, "Oil");
    public static Item HeavyOilResidue { get; } = new(new Guid("539ba4fe-737b-4ccd-9dff-b25cf26ab68d"), "HeavyOilResidue", ItemType.Fluid, "Oil");
    public static Item Rubber { get; } = new(new Guid("df4ae92f-8ef1-4294-9405-a0de20de4df5"), "Rubber", ItemType.Solid, "Oil");
    public static Item Fuel { get; } = new(new Guid("6db6efa9-ebab-442c-8d20-27f6ae8fb5fd"), "Fuel", ItemType.Fluid, "Oil");
    public static Item PolymerResin { get; } = new(new Guid("08df7f2a-7c79-44d0-8abd-2ed057c203cc"), "PolymerResin", ItemType.Solid, "Oil");
    public static Item Turbofuel { get; } = new(new Guid("48c6ca1b-585f-4389-ba20-660b15416d97"), "Turbofuel", ItemType.Fluid, "Oil");
    public static Item RocketFuel { get; } = new(new Guid("07b1ecc2-8c91-4572-a2a6-2852408bf372"), "RocketFuel", ItemType.Fluid, "Oil");
    public static Item IonizedFuel { get; } = new(new Guid("152e4a1d-ce7f-439d-b993-395bcf301c91"), "IonizedFuel", ItemType.Fluid, "Oil");
    // Steel
    public static Item SteelIngot { get; } = new(new Guid("0060180f-cfb2-4d51-9e23-3cc3cc222ae4"), "SteelIngot", ItemType.Solid, "Steel");
    public static Item SteelBeam { get; } = new(new Guid("2ca25034-d2d1-49cd-bd1c-87512c022460"), "SteelBeam", ItemType.Solid, "Steel");
    public static Item SteelPipe { get; } = new(new Guid("6d4004ee-aa04-4540-be30-9a8cccc54d55"), "SteelPipe", ItemType.Solid, "Steel");
    // Water
    public static Item Water { get; } = new(new Guid("81a9b774-7ff9-4a25-857d-25c368a8738b"), "Water", ItemType.Fluid, "Water");
    // Nitrogen
    public static Item NitrogenGas { get; } = new(new Guid("3c7d0a5e-0052-4956-9a1e-b616ac305c50"), "NitrogenGas", ItemType.Fluid, "Nitrogen");
    // Bauxite
    public static Item Bauxite { get; } = new(new Guid("77d4985b-77d4-4836-a83c-c63b8d9031fe"), "Bauxite", ItemType.Solid, "Bauxite");
    public static Item AluminaSolution { get; } = new(new Guid("eb1c4841-f1a5-47e9-8064-197264f3b9f8"), "AluminaSolution", ItemType.Fluid, "Bauxite");
    public static Item AluminumScrap { get; } = new(new Guid("7f84bf6d-d3a7-4426-b40a-ebc950b53a61"), "AluminumScrap", ItemType.Solid, "Bauxite");
    public static Item AluminumIngot { get; } = new(new Guid("b0ff5c20-cea8-4d0b-b586-b264591e5802"), "AluminumIngot", ItemType.Solid, "Bauxite");
    public static Item AluminumCasing { get; } = new(new Guid("ab6a70d4-17c3-4b79-a232-aaf8e6f63d68"), "AluminumCasing", ItemType.Solid, "Bauxite");
    public static Item AlcladAluminumSheet { get; } = new(new Guid("a4f55a2d-4c2f-4d1f-8a8e-17e4939ebc3e"), "AlcladAluminumSheet", ItemType.Solid, "Bauxite");
    // Uranium
    public static Item Uranium { get; } = new(new Guid("c7f0f572-c725-417a-8fcd-0c00a01da951"), "Uranium", ItemType.Solid, "Uranium");
    public static Item EncasedUraniumCell { get; } = new(new Guid("c68ab1c0-33d1-49f0-91f7-de9ab1a690a4"), "EncasedUraniumCell", ItemType.Solid, "Uranium");
    public static Item UraniumFuelRod { get; } = new(new Guid("709be26d-2a7b-411e-b74a-1c8bc8c94866"), "UraniumFuelRod", ItemType.Solid, "Uranium");
    public static Item UraniumWaste { get; } = new(new Guid("92354fd8-9d76-428a-a10f-8167aa73deba"), "UraniumWaste", ItemType.Solid, "Uranium");
    public static Item NonFissileUranium { get; } = new(new Guid("9d8a2700-e7ee-447e-86bb-8ba465f17deb"), "NonFissileUranium", ItemType.Solid, "Uranium");
    public static Item PlutoniumPellet { get; } = new(new Guid("4dd3e3a2-02b8-4319-b45f-68df05773126"), "PlutoniumPellet", ItemType.Solid, "Uranium");
    public static Item EncasedPlutoniumCell { get; } = new(new Guid("9bedc070-7711-4830-b112-eb3e087315d0"), "EncasedPlutoniumCell", ItemType.Solid, "Uranium");
    public static Item PlutoniumFuelRod { get; } = new(new Guid("59594a7b-ba35-4a9a-9694-0ed2061e4dc6"), "PlutoniumFuelRod", ItemType.Solid, "Uranium");
    public static Item PlutoniumWaste { get; } = new(new Guid("a9fcbb56-3e89-4cc5-be4c-2c716a145c80"), "PlutoniumWaste", ItemType.Solid, "Uranium");
    public static Item Ficsonium { get; } = new(new Guid("264c0d5e-185c-4253-9f61-944e7997554c"), "Ficsonium", ItemType.Solid, "Uranium");
    public static Item FicsoniumFuelRod { get; } = new(new Guid("01b672b5-062b-4ec8-93dd-c5d0b0fd50c3"), "FicsoniumFuelRod", ItemType.Solid, "Uranium");
    // MixedInput
    public static Item AILimiter { get; } = new(new Guid("07bbb206-f7f5-4038-8231-ebe3d258c202"), "AILimiter", ItemType.Solid, "MixedInput");
    public static Item BlackPowder { get; } = new(new Guid("ae37486f-d91f-4d69-adf5-acf19a3c23b3"), "BlackPowder", ItemType.Solid, "MixedInput");
    public static Item EncasedIndustrialBeam { get; } = new(new Guid("45737f3b-3009-4f99-b44a-f73a26ed34fe"), "EncasedIndustrialBeam", ItemType.Solid, "MixedInput");
    public static Item Stator { get; } = new(new Guid("3d622ae2-860f-4f8e-b728-a4b319c6c76a"), "Stator", ItemType.Solid, "MixedInput");
    public static Item Motor { get; } = new(new Guid("8aa7a040-5c6d-4d58-9353-19a681f4f7ad"), "Motor", ItemType.Solid, "MixedInput");
    public static Item AutomatedWiring { get; } = new(new Guid("efc62b61-6c04-45ee-908a-1de46d741ff9"), "AutomatedWiring", ItemType.Solid, "MixedInput");
    public static Item VersatileFramework { get; } = new(new Guid("62490db5-273a-4a71-8863-16e6b89a2a93"), "VersatileFramework", ItemType.Solid, "MixedInput");
    public static Item ElectromagneticControlRod { get; } = new(new Guid("e64a9b89-0c9f-46fa-8c2b-73d813b38bb1"), "ElectromagneticControlRod", ItemType.Solid, "MixedInput");
    public static Item MagneticFieldGenerator { get; } = new(new Guid("4dd561d5-eadb-4b76-b60f-5ae4dc206524"), "MagneticFieldGenerator", ItemType.Solid, "MixedInput");
    public static Item SulfuricAcid { get; } = new(new Guid("5b91c08a-9877-41df-83f4-ce893cd50ff5"), "SulfuricAcid", ItemType.Fluid, "MixedInput");
    public static Item NitricAcid { get; } = new(new Guid("5ab4a659-878f-4ce8-914a-97017ae993c0"), "NitricAcid", ItemType.Fluid, "MixedInput");
    public static Item CompactedCoal { get; } = new(new Guid("2d9b876c-d79b-4b6a-850f-c5df57bdf2e5"), "CompactedCoal", ItemType.Solid, "MixedInput");
    public static Item Battery { get; } = new(new Guid("b1e951a4-ec85-43e4-97f8-1d2c1d7a18d9"), "Battery", ItemType.Solid, "MixedInput");
    public static Item HeatSink { get; } = new(new Guid("5ed23bb4-50c7-4d2e-8287-ae7c6518c1bc"), "HeatSink", ItemType.Solid, "MixedInput");
    public static Item CircuitBoard { get; } = new(new Guid("ffda481f-cd23-4aa1-a005-42f004563a3c"), "CircuitBoard", ItemType.Solid, "MixedInput");
    public static Item Computer { get; } = new(new Guid("6a2426b2-80ac-4c2e-b2d3-bc6072f1b1ea"), "Computer", ItemType.Solid, "MixedInput");
    public static Item HighSpeedConnector { get; } = new(new Guid("2f46c490-573c-4e61-9a22-845ff884557e"), "HighSpeedConnector", ItemType.Solid, "MixedInput");
    public static Item Supercomputer { get; } = new(new Guid("53e171ea-6fd1-437b-b65f-95129550d98c"), "Supercomputer", ItemType.Solid, "MixedInput");
    public static Item CrystalOscillator { get; } = new(new Guid("34ae95f0-8a10-4d93-857f-bb320ea0ef04"), "CrystalOscillator", ItemType.Solid, "MixedInput");
    public static Item HeavyModularFrame { get; } = new(new Guid("8a369d50-a8e2-4679-931d-8644c76b2427"), "HeavyModularFrame", ItemType.Solid, "MixedInput");
    public static Item FusedModularFrame { get; } = new(new Guid("e731aea5-4a70-4472-9212-6c8bd32b58b4"), "FusedModularFrame", ItemType.Solid, "MixedInput");
    public static Item RadioControlUnit { get; } = new(new Guid("6bbc8000-001f-476a-8220-260116e356de"), "RadioControlUnit", ItemType.Solid, "MixedInput");
    public static Item PressureConversionCube { get; } = new(new Guid("3c0efffd-4697-4ea4-bcca-ca577d3faaf6"), "PressureConversionCube", ItemType.Solid, "MixedInput");
    public static Item NuclearPasta { get; } = new(new Guid("fd75bfd1-1145-41d6-b822-99a3ba13dc03"), "NuclearPasta", ItemType.Solid, "MixedInput");
    public static Item SingularityCell { get; } = new(new Guid("340e529e-e1a8-4f39-9d91-74d3c280bb50"), "SingularityCell", ItemType.Solid, "MixedInput");
    public static Item PowerShard { get; } = new(new Guid("bc5b38f2-3267-4b8c-b303-092ba954d78a"), "PowerShard", ItemType.Solid, "MixedInput");
    public static Item SuperpositionOscillator { get; } = new(new Guid("2854b1fc-c056-4bf8-a574-d4ffe32cbb51"), "SuperpositionOscillator", ItemType.Solid, "MixedInput");
    public static Item NeuralQuantumProcessor { get; } = new(new Guid("09c85adf-dcfc-4cfa-af11-23a8184e0e6b"), "NeuralQuantumProcessor", ItemType.Solid, "MixedInput");
    public static Item AIExpansionServer { get; } = new(new Guid("f25024f1-1e57-49a9-9fce-004d7e4cd01e"), "AIExpansionServer", ItemType.Solid, "MixedInput");
    public static Item AlienPowerMatrix { get; } = new(new Guid("12a3a551-ec87-4795-b4c1-23ef36dbff15"), "AlienPowerMatrix", ItemType.Solid, "MixedInput");

    // Every item, in the order of recipes.json.
    public static List<Item> All =>
    [
        IronOre, IronIngot, IronPlate, IronRod, Screw, IronRebar, Rotor, ReinforcedIronPlate,
        ModularFrame, SmartPlating, CopperOre, CopperIngot, Wire, Cable, CopperSheet, CopperPowder,
        CateriumOre, CateriumIngot, Quickwire, Limestone, Concrete, RawQuartz, QuartzCrystal, Silica,
        Coal, Diamonds, TimeCrystal, Sulfur, Sam, ReanimatedSam, DarkMatterResidue, ExcitedPhotonicMatter,
        DarkMatterCrystal, FicsiteIngot, FicsiteTrigon, SAMFluctuator, CrudeOil, Plastic, HeavyOilResidue, Rubber,
        Fuel, PolymerResin, Turbofuel, RocketFuel, IonizedFuel, SteelIngot, SteelBeam, SteelPipe,
        Water, NitrogenGas, Bauxite, AluminaSolution, AluminumScrap, AluminumIngot, AluminumCasing, AlcladAluminumSheet,
        Uranium, EncasedUraniumCell, UraniumFuelRod, UraniumWaste, NonFissileUranium, PlutoniumPellet, EncasedPlutoniumCell, PlutoniumFuelRod,
        PlutoniumWaste, Ficsonium, FicsoniumFuelRod, AILimiter, BlackPowder, EncasedIndustrialBeam, Stator, Motor,
        AutomatedWiring, VersatileFramework, ElectromagneticControlRod, MagneticFieldGenerator, SulfuricAcid, NitricAcid, CompactedCoal, Battery,
        HeatSink, CircuitBoard, Computer, HighSpeedConnector, Supercomputer, CrystalOscillator, HeavyModularFrame, FusedModularFrame,
        RadioControlUnit, PressureConversionCube, NuclearPasta, SingularityCell, PowerShard, SuperpositionOscillator, NeuralQuantumProcessor, AIExpansionServer,
        AlienPowerMatrix
    ];

    // The item with this name, for [InlineData] (an attribute can only hold simple values like text, not an object).
    // Use it with nameof, like [InlineData(nameof(TestItems.IronOre))], so a typo still does not compile.
    public static Item Get(string name) => All.Single(item => item.Name == name);

    // The same, but null stays null (for a step with no input, like an ore).
    public static Item? GetOrNull(string? name) => name is null ? null : Get(name);
}
