using EFT;
using EFT.InventoryLogic;

namespace Foldables.Models;

public class BusyInsertError(Item item) : InventoryError
{
    public override string ToString()
    {
        return $"Cannot insert {item} when container is busy";
    }

    public override string GetLocalizedDescription()
    {
        return "Container is busy".Localized();
    }
}
