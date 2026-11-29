using System;
using System.Collections.Generic;

namespace LethalLegends.Tracking
{
    internal static class ScrapCatalog
    {
        private static readonly HashSet<string> VanillaScrap =
            new(StringComparer.Ordinal)
            {
                "7Ball",
                "Airhorn",
                "BabyKiwiEgg",
                "Bell",
                "BigBolt",
                "BottleBin",
                "Brush",
                "Candy",
                "CashRegister",
                "ChemicalJug",
                "Clock",
                "ClownHorn",
                "Cog1",
                "ComedyMask",
                "ControlPad",
                "Dentures",
                "DiyFlashbang",
                "DustPan",
                "EasterEgg",
                "EggBeater",
                "EnginePart1",
                "FancyCup",
                "FancyLamp",
                "FancyPainting",
                "FishTestProp",
                "FlashLaserPointer",
                "Flask",
                "GarbageLid",
                "GiftBox",
                "GoldBar",
                "Hairdryer",
                "Knife",
                "LungApparatus",
                "MagnifyingGlass",
                "MetalSheet",
                "MoldPan",
                "Mug",
                "PerfumeBottle",
                "Phone",
                "PickleJar",
                "PillBottle",
                "PlasticCup",
                "RedLocustHive",
                "Remote",
                "Ring",
                "RobotToy",
                "RubberDuck",
                "SeveredBone",
                "SeveredBoneRib",
                "SeveredEar",
                "SeveredFoot",
                "SeveredHand",
                "SeveredHeart",
                "SeveredThigh",
                "SeveredTongue",
                "Shotgun",
                "SoccerBall",
                "SodaCanRed",
                "SteeringWheel",
                "StopSign",
                "TeaKettle",
                "ToiletPaperRolls",
                "Toothpaste",
                "ToyCube",
                "ToyTrain",
                "TragedyMask",
                "WhoopieCushion",
                "YieldSign",
                "Zeddog"
            };

        public static int TotalCount => VanillaScrap.Count;

        public static bool IsVanilla(string assetName)
        {
            return VanillaScrap.Contains(assetName);
        }

        public static bool ContainsAll(HashSet<string> collection)
        {
            return VanillaScrap.IsSubsetOf(collection);
        }
    }
}