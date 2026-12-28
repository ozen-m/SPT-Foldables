/*
    Foldables - You can now fold backpacks and vests!
    Copyright (C) 2026  ozen-m

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published by
    the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/

using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Configuration;
using EFT.InventoryLogic;
using Foldables.Models.Items;
using Foldables.Models.Templates;
using Foldables.Patches.Operations.InRaid;
using Foldables.Utils;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using Object = Il2CppSystem.Object;

namespace Foldables;

[BepInPlugin("com.ozen.foldables", "Foldables", "2.0.0")]
[BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("com.ozen.continuousloadammo", BepInDependency.DependencyFlags.SoftDependency)]
[BepInIncompatibility("com.kaan.qol")]
public class Foldables : BasePlugin
{
    private const string BackpackId = "5448e53e4bdc2d60728b4567";
    private const string VestId = "6ae864717886424b15086333";
    private const string HeadSetId = "6ae86a4e6c78892bbb058931";
    private const string HelmetHeadSetId = "6ae86a506eb374e787058932";

    public static ConfigEntry<bool> FoldWhileEquipped { get; private set; }
    public static ConfigEntry<bool> ShowSpillDialog { get; private set; }
    public static ConfigEntry<bool> FoldWhileDragging { get; private set; }
    public static ConfigEntry<KeyboardShortcut> FoldWhileDragHotkey { get; private set; }

    public override void Load()
    {
        L.SetLogger(Log);

        Il2CppInjection.RegisterAll(typeof(Foldables).Assembly, Log);

        // Mappings
        // Backpacks
        JsonTypes.TypeTable[BackpackId] = typeof(FoldableBackpack).ToIl2Cpp();
        JsonTypes.TemplateTypeTable[BackpackId] = typeof(FoldableBackpackTemplate).ToIl2Cpp();
        JsonTypes.ItemConstructors[BackpackId] = new Func<string, Object, Item>(
            (id, template) => new FoldableBackpack(id, (FoldableBackpackTemplate)template)
        );

        // ChestRig
        JsonTypes.TypeTable[VestId] = typeof(FoldableVest).ToIl2Cpp();
        JsonTypes.TemplateTypeTable[VestId] = typeof(FoldableVestTemplate).ToIl2Cpp();
        JsonTypes.ItemConstructors[VestId] = new Func<string, Object, Item>(
            (id, template) => new FoldableVest(id, (FoldableVestTemplate)template)
        );

        // HeadSet
        JsonTypes.TypeTable[HeadSetId] = typeof(FoldableHeadphones).ToIl2Cpp();
        JsonTypes.TemplateTypeTable[HeadSetId] = typeof(FoldableHeadphonesTemplate).ToIl2Cpp();
        JsonTypes.ItemConstructors[HeadSetId] = new Func<string, Object, Item>(
            (id, template) => new FoldableHeadphones(id, (FoldableHeadphonesTemplate)template)
        );

        // Helmet HeadSet
        JsonTypes.TypeTable[HelmetHeadSetId] = typeof(FoldableHelmetHeadSet).ToIl2Cpp();
        JsonTypes.TemplateTypeTable[HelmetHeadSetId] = typeof(FoldableHelmetHeadSetTemplate).ToIl2Cpp();
        JsonTypes.ItemConstructors[HelmetHeadSetId] = new Func<string, Object, Item>(
            (id, template) => new FoldableHelmetHeadSet(id, (FoldableHelmetHeadSetTemplate)template)
        );

        // Add custom types to sorting
        AddTypesToItemSorter();

        var patchManager = new PatchManager(this, true);
        patchManager.EnablePatches();

        // Mod compatibilities
        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("com.ozen.continuousloadammo"))
        {
            patchManager.EnablePatch(new InventoryScreenClosePatch());
        }

        FoldWhileEquipped = Config.Bind(
            "General",
            "Fold While Equipped",
            true,
            new ConfigDescription("Allow folding while gear is equipped", null, new ConfigurationManagerAttributes() { Order = 3 })
        );
        ShowSpillDialog = Config.Bind(
            "General",
            "Spill Confirmation",
            true,
            new ConfigDescription(
                "Confirm if player wants to spill non empty container items, if possible. If disabled, always spill items without asking",
                null,
                new ConfigurationManagerAttributes() { Order = 2 }
            )
        );
        FoldWhileDragging = Config.Bind(
            "Experimental",
            "Fold While Dragging",
            false,
            new ConfigDescription(
                "Enable folding/unfolding while dragging an item using a hotkey",
                null,
                new ConfigurationManagerAttributes() { Order = 1, IsAdvanced = true }
            )
        );
        FoldWhileDragHotkey = Config.Bind(
            "Experimental",
            "Dragging Hotkey",
            new KeyboardShortcut(KeyCode.None),
            new ConfigDescription(
                "Key used to fold/unfold while dragging",
                null,
                new ConfigurationManagerAttributes() { Order = 0, IsAdvanced = true }
            )
        );
    }

    private static void AddTypesToItemSorter()
    {
        // Insert instead of replace?
        var backpackIndex = ItemSorter.IndexOf(typeof(Backpack).ToIl2Cpp());
        ItemSorter._itemSuccessors.Insert(backpackIndex, typeof(FoldableBackpack).ToIl2Cpp());

        var vestIndex = ItemSorter.IndexOf(typeof(ChestRig).ToIl2Cpp());
        ItemSorter._itemSuccessors.Insert(vestIndex, typeof(FoldableVest).ToIl2Cpp());

        var headSetIndex = ItemSorter.IndexOf(typeof(HeadSet).ToIl2Cpp());
        ItemSorter._itemSuccessors.Insert(headSetIndex, typeof(FoldableHeadphones).ToIl2Cpp());

        var helmetHeadSetIndex = ItemSorter.IndexOf(typeof(HelmetHeadSet).ToIl2Cpp());
        ItemSorter._itemSuccessors.Insert(helmetHeadSetIndex, typeof(FoldableHelmetHeadSet).ToIl2Cpp());
    }
}
