// ReSharper disable UnassignedField.Global

using EFT.InventoryLogic;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using SPTushonka.GameClasses;

namespace Foldables.Models.Templates;

[GameClass]
public partial class FoldableBackpackTemplate : BackpackTemplate, IExtendedFoldableComponentTemplate
{
    public Il2CppValueField<bool> Foldable;

    [GameField]
    public partial string FoldedSlot { get; set; }

    [GameField]
    public partial int SizeReduceRight { get; set; }

    [GameField]
    public partial int SizeReduceDown { get; set; }

    [GameField]
    public partial float FoldingTime { get; set; }
}
