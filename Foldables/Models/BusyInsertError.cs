using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;

namespace Foldables.Models;

public class BusyInsertError(IntPtr pointer) : InventoryError(pointer)
{
    public static readonly BusyInsertError New = new();

    private BusyInsertError()
        : this(ClassInjector.DerivedConstructorPointer<BusyInsertError>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<InventoryError>(this);
    }

    public override string ToString()
    {
        return "Cannot insert when container is busy";
    }

    public override string GetLocalizedDescription()
    {
        return "Container is busy".Localized();
    }
}
