using EFT;
using EFT.InventoryLogic;

namespace Foldables.Models;

public class FoldedInsertError : InventoryError
{
    public static readonly FoldedInsertError New = new();

    private FoldedInsertError() { }

    public override string ToString()
    {
        return "Cannot insert when container is folded";
    }

    public override string GetLocalizedDescription()
    {
        return "Container is folded".Localized();
    }
}
