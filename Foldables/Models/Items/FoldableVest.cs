using System;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using Foldables.Models.Templates;
using Foldables.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Fields;

namespace Foldables.Models.Items;

public class FoldableVest(IntPtr pointer) : ChestRig(pointer), IFoldable
{
    [Il2Cpp<ComponentAttribute>]
    public readonly Il2CppReferenceField<ExtendedFoldableComponent> Foldable;

    public bool Folded => Foldable is { Value.Folded: true };
    public int SizeReduceRight => GetTemplate<FoldableVestTemplate>().SizeReduceRight;
    public int SizeReduceDown => GetTemplate<FoldableVestTemplate>().SizeReduceDown;
    public float FoldingTime => GetTemplate<FoldableVestTemplate>().FoldingTime;

    public FoldableVest(string id, FoldableVestTemplate template)
        : this(ClassInjector.DerivedConstructorPointer<FoldableVest>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<ChestRig>(this, id, template);

        if (template.Foldable)
        {
            Foldable.Value = new ExtendedFoldableComponent(this, template);
            Components.Add(Foldable.Value);
        }
    }

    public override OperationResult Apply(ItemController itemController, Item item, int count, bool simulate)
    {
        if (Folded)
        {
            return FoldedInsertError.New;
        }
        if (this.IsFolding(itemController))
        {
            return BusyInsertError.New;
        }
        return base.Apply(itemController, item, count, simulate);
    }

    public override int GetHashSum()
    {
        var hashSum = base.GetHashSum();
        if (Foldable != null)
        {
            hashSum = hashSum * 27 + Folded.GetHashCode();
        }
        return hashSum;
    }
}
