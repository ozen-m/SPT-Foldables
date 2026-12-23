using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Foldables.Models.Templates;
using Foldables.Utils;
using SPTushonka.GameClasses;

namespace Foldables.Models.Items;

[GameClass]
public partial class FoldableBackpack : Backpack, IFoldable
{
    [GameComponent]
    public partial ExtendedFoldableComponent Foldable { get; set; }

    public bool Folded => Foldable is { Folded: true };
    public int SizeReduceRight => GetTemplate<FoldableBackpackTemplate>().SizeReduceRight;
    public int SizeReduceDown => GetTemplate<FoldableBackpackTemplate>().SizeReduceDown;
    public float FoldingTime => GetTemplate<FoldableBackpackTemplate>().FoldingTime;

    public partial FoldableBackpack(string id, FoldableBackpackTemplate template);

    partial void OnCreated(string id, FoldableBackpackTemplate template)
    {
        if (template.Foldable)
        {
            Foldable = new ExtendedFoldableComponent(this, template);
            Components.Add(Foldable);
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
