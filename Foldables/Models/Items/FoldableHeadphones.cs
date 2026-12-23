using EFT.InventoryLogic;
using Foldables.Models.Templates;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.GameClasses;

namespace Foldables.Models.Items;

[GameClass]
public partial class FoldableHeadphones : HeadSet, IFoldable
{
    [GameComponent]
    public partial ExtendedFoldableComponent Foldable { get; set; }

    public bool Folded => Foldable is { Folded: true };
    public int SizeReduceRight => GetTemplate<FoldableHeadphonesTemplate>().SizeReduceRight;
    public int SizeReduceDown => GetTemplate<FoldableHeadphonesTemplate>().SizeReduceDown;
    public float FoldingTime => GetTemplate<FoldableHeadphonesTemplate>().FoldingTime;

    public FoldableHeadphones(string id, FoldableHeadphonesTemplate template)
        : this(ClassInjector.DerivedConstructorPointer<FoldableHeadphones>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<HeadSet>(this, id, template);

        if (template.Foldable)
        {
            Foldable = new ExtendedFoldableComponent(this, template);
            Components.Add(Foldable);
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
