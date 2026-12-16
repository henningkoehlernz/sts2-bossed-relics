using BaseLib.Config;
using MegaCrit.Sts2.Core.Models;

namespace BossedRelics.BossedRelicsCode;

internal class BossedModConfig : SimpleModConfig
{
   public static bool AlchemicalCoffer { get; set; } = true;
   public static bool ArcaneScroll { get; set; } = true;
   public static bool ArchaicTooth { get; set; } = true;
   public static bool Astrolabe { get; set; } = true;
   public static bool BeautifulBracelet { get; set; } = true;
   public static bool CallingBell { get; set; } = true;
   public static bool Cauldron { get; set; } = true;
   public static bool ChoicesParadox { get; set; } = true;
   public static bool Claws { get; set; } = true;
   public static bool CursedPearl { get; set; } = true;
   public static bool DistinguishedCape { get; set; } = true;
   public static bool DollysMirror { get; set; } = true;
   public static bool DowsingRod { get; set; } = true;
   public static bool Driftwood { get; set; } = true;
   public static bool DustyTome { get; set; } = true;
   public static bool Ectoplasm { get; set; } = true;
   public static bool ElectricShrymp { get; set; } = true;
   public static bool EmptyCage { get; set; } = true;
   public static bool FurCoat { get; set; } = true;
   public static bool GlassEye { get; set; } = true;
   public static bool Glitter { get; set; } = true;
   public static bool GnarledHammer { get; set; } = true;
   public static bool GoldenCompass { get; set; } = true;
   public static bool GoldenPearl { get; set; } = true;
   public static bool HeftyTablet { get; set; } = true;
   public static bool JewelryBox { get; set; } = true;
   public static bool Kaleidoscope { get; set; } = true;
   public static bool Kifuda { get; set; } = true;
   public static bool LargeCapsule { get; set; } = true;
   public static bool LavaRock { get; set; } = true;
   public static bool LeadPaperweight { get; set; } = true;
   public static bool LeafyPoultice { get; set; } = true;
   public static bool LeesWaffle { get; set; } = true;
   public static bool LizardTail { get; set; } = true;
   public static bool LoomingFruit { get; set; } = true;
   public static bool LordsParasol { get; set; } = true;
   public static bool LostCoffer { get; set; } = true;
   public static bool Mango { get; set; } = true;
   public static bool MeatCleaver { get; set; } = true;
   public static bool OldCoin { get; set; } = true;
   public static bool Orrery { get; set; } = true;
   public static bool NeowsBones { get; set; } = true;
   public static bool NeowsSacrifice { get; set; } = true;
   public static bool NeowsTalisman { get; set; } = true;
   public static bool NeowsTorment { get; set; } = true;
   public static bool NewLeaf { get; set; } = true;
   public static bool NutritiousOyster { get; set; } = true;
   public static bool NutritiousSoup { get; set; } = true;
   public static bool PaelsClaw { get; set; } = true;
   public static bool PaelsEye { get; set; } = true;
   public static bool PaelsGrowth { get; set; } = true;
   public static bool PaelsHorn { get; set; } = true;
   public static bool PaelsLegion { get; set; } = true;
   public static bool PaelsTooth { get; set; } = true;
   public static bool PandorasBox { get; set; } = true;
   public static bool Pear { get; set; } = true;
   public static bool PhialHolster { get; set; } = true;
   public static bool Pomander { get; set; } = true;
   public static bool PrecariousShears { get; set; } = true;
   public static bool PreciseScissors { get; set; } = true;
   public static bool PreservedFog { get; set; } = true;
   public static bool PunchDagger { get; set; } = true;
   public static bool RadiantPearl { get; set; } = true;
   public static bool RoyalStamp { get; set; } = true;
   public static bool RunicPyramid { get; set; } = true;
   public static bool SandCastle { get; set; } = true;
   public static bool SeaGlass { get; set; } = true;
   public static bool SereTalon { get; set; } = true;
   public static bool ScrollBoxes { get; set; } = true;
   public static bool SignetRing { get; set; } = true;
   public static bool SilkenTress { get; set; } = true;
   public static bool SilverCrucible { get; set; } = true;
   public static bool SmallCapsule { get; set; } = true;
   public static bool Storybook { get; set; } = true;
   public static bool Strawberry { get; set; } = true;
   public static bool TanxsWhistle { get; set; } = true;
   public static bool TinyMailbox { get; set; } = true;
   public static bool TouchOfOrobas { get; set; } = true;
   public static bool ToyBox { get; set; } = true;
   public static bool TriBoomerang { get; set; } = true;
   public static bool WarPaint { get; set; } = true;
   public static bool Whetstone { get; set; } = true;
   public static bool WingedBoots { get; set; } = true;
   public static bool YummyCookie { get; set; } = true;

   private static bool IsBossed(string relicName, bool shouldExist)
   {
      bool? result = typeof(BossedModConfig).GetProperty(relicName)?.GetValue(null) as bool?;
      if (shouldExist && result == null)
         MainFile.Logger.Warn("No config property for " + relicName);
      return result.GetValueOrDefault(false);
   }

   public static bool IsBossed<T>(bool shouldExist = true) where T : RelicModel
   {
      return IsBossed(typeof(T).Name, shouldExist);
   }

   public static bool IsBossed(RelicModel relic, bool shouldExist = true)
   {
      return IsBossed(relic.GetType().Name, shouldExist);
   }
}
