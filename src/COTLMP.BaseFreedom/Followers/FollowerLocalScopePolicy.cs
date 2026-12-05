using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;

namespace COTLMP.BaseFreedom.Followers;

internal static class FollowerLocalScopePolicy
{
    internal static readonly HashSet<string> SafeCommands = new(StringComparer.Ordinal)
    {
        "None",
        "GiveWorkerCommand_2",
        "ChangeRole",
        "Talk",
        "MakeDemand",
        "BedRest",
        "Murder",
        "ExtortMoney",
        "Dance",
        "Gift",
        "Imprison",
        "CutTrees",
        "ForageBerries",
        "ClearWeeds",
        "ClearRubble",
        "Romance",
        "WakeUp",
        "EatSomething",
        "Sleep",
        "WorshipAtShrine",
        "Build",
        "NoAvailablePrisons",
        "Cook_2",
        "Meal",
        "MealGrass",
        "MealPoop",
        "MealGoodFish",
        "MealFollowerMeat",
        "MealGreat",
        "MealMushrooms",
        "MealMeat",
        "AreYouSure",
        "AreYouSureYes",
        "AreYouSureNo",
        "Study",
        "Intimidate",
        "Bribe",
        "Ascend",
        "Surveillance",
        "Farmer_2",
        "FaithEnforcer",
        "TaxEnforcer",
        "CollectTax",
        "Gift_Small",
        "Gift_Medium",
        "Gift_Necklace1",
        "Gift_Necklace2",
        "Gift_Necklace3",
        "Gift_Necklace4",
        "Gift_Necklace5",
        "Janitor_2",
        "Bless",
        "MealGreatFish",
        "MealBadFish",
        "RemoveNecklace",
        "Reeducate",
        "Refiner_2",
        "MealBerries",
        "MealMediumVeg",
        "MealMixedLow",
        "MealMixedMedium",
        "MealMixedHigh",
        "MealDeadly",
        "MealMeatLow",
        "MealMeatHigh",
        "ViewTraits",
        "NextPage",
        "PetDog",
        "Gift_Necklace_Light",
        "Gift_Necklace_Dark",
        "Gift_Necklace_Missionary",
        "Gift_Necklace_Demonic",
        "Gift_Necklace_Loyalty",
        "Undertaker",
        "Gift_Necklace_Gold_Skull",
        "MealBurnt",
        "Bully",
        "Reassure",
        "MealEgg",
        "Brew",
        "DrinkSomething",
        "DrinkBeer",
        "DrinkGin",
        "DrinkCocktail",
        "DrinkWine",
        "DrinkMushroomJuice",
        "DrinkPoopJuice",
        "DrinkEggnog",
        "CuddleBaby",
        "HideNecklace",
        "ShowNecklace",
        "RemoveItem",
        "Hide",
        "Show",
        "SendToDaycare",
        "PetFollower",
        "MealSpicy",
        "MealSnowFruit",
        "Medic",
        "Rancher",
        "Logistics",
        "Gift_Necklace_Deaths_Door",
        "Gift_Necklace_Winter",
        "Gift_Necklace_Frozen",
        "Gift_Necklace_Weird",
        "Gift_Necklace_Targeted",
        "Handyman",
        "TraitManipulator",
        "DrinkChilli",
        "DrinkLightning",
        "DrinkSin",
        "DrinkGrass",
        "PrevPage",
        "MealMilkBad",
        "MealMilkGood",
        "MealMilkGreat",
        "MineRotstone",
        "DrinkMilkshake",
        "Give_Animal_Pet",
        "Give_Goat_Pet",
        "Give_Cow_Pet",
        "Give_Spider_Pet",
        "Give_Llama_Pet",
        "Give_Crab_Pet",
        "Give_Snail_Pet",
        "Give_Turtle_Pet"
    };

    internal static readonly HashSet<string> OriginalPathCommands = new(StringComparer.Ordinal)
    {
        "GiveLeaderItem",
        "LevelUp"
    };

    internal static bool IsSafeCommand(string command)
    {
        return SafeCommands.Contains(command);
    }

    internal static bool RequiresOriginalPath(string command)
    {
        return OriginalPathCommands.Contains(command);
    }

    internal static bool ConfigureLegacyControllerSets(ManualLogSource log)
    {
        const BindingFlags flags =
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        Type controllerType = typeof(IndependentFollowerInteractionController);
        FieldInfo? allowedField = controllerType.GetField("AllowedLeafCommands", flags);
        FieldInfo? rejectedTasksField = controllerType.GetField("RejectedTaskTypes", flags);
        FieldInfo? rejectedTraitsField = controllerType.GetField("RejectedTraitNames", flags);

        if (allowedField?.GetValue(null) is not HashSet<string> allowedCommands ||
            rejectedTasksField?.GetValue(null) is not HashSet<string> rejectedTasks ||
            rejectedTraitsField?.GetValue(null) is not HashSet<string> rejectedTraits)
        {
            log.LogWarning(
                "[BF-FOLLOWER] ROUTINE_SCOPE_FAILED reason=legacy-controller-contract-missing");
            return false;
        }

        allowedCommands.Clear();
        foreach (string command in SafeCommands)
        {
            allowedCommands.Add(command);
        }

        rejectedTasks.Clear();
        rejectedTasks.Add("Floating");
        rejectedTraits.Clear();

        log.LogInfo(
            $"[BF-FOLLOWER] ROUTINE_SCOPE safeCommands={SafeCommands.Count} " +
            "sleep=true cursed-routine=true unique-routine=true " +
            "poet=true fluteLover=true spy=true " +
            "fallback=quest-tutorial-level-up-active-special-sequence");
        return true;
    }
}
