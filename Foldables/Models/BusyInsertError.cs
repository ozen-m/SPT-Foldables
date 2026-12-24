using EFT;
using EFT.InventoryLogic;

namespace Foldables.Models;

public class BusyInsertError : InventoryError
{
    public static readonly BusyInsertError New = new();

    private BusyInsertError() { }

    public override string ToString()
    {
        return "Cannot insert when container is busy";
    }

    public override string GetLocalizedDescription()
    {
        return "Container is busy".Localized();
    }
}
