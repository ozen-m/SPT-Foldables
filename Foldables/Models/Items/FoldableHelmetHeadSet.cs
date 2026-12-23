using System;
using EFT;
using EFT.InventoryLogic;
using Foldables.Models.Templates;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Fields;

namespace Foldables.Models.Items;

public class FoldableHelmetHeadSet : HelmetHeadSet, IFoldable
{
    public FoldableHelmetHeadSet(IntPtr pointer)
        : base(pointer) { }

    [Il2Cpp<ComponentAttribute>]
    public readonly Il2CppReferenceField<ExtendedFoldableComponent> Foldable;

    public bool Folded => Foldable is { Value.Folded: true };
    public int SizeReduceRight => GetTemplate<FoldableHelmetHeadSetTemplate>().SizeReduceRight;
    public int SizeReduceDown => GetTemplate<FoldableHelmetHeadSetTemplate>().SizeReduceDown;
    public float FoldingTime => GetTemplate<FoldableHelmetHeadSetTemplate>().FoldingTime;

    protected FoldableHelmetHeadSet(IntPtr pointer, string id, FoldableHelmetHeadSetTemplate template)
        : base(pointer)
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<HelmetHeadSet>(this, id, template);
    }

    public FoldableHelmetHeadSet(string id, FoldableHelmetHeadSetTemplate template)
        : this(ClassInjector.DerivedConstructorPointer<FoldableHelmetHeadSet>(), id, template)
    {
        if (template.Foldable)
        {
            Foldable.Value = new ExtendedFoldableComponent(this, template);
            Components.Add(Foldable.Value);
        }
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
