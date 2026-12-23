using System;
using EFT;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;

namespace Foldables.Models;

public class FoldedInsertError(IntPtr pointer) : InventoryError(pointer)
{
    public static readonly FoldedInsertError New = new();

    private FoldedInsertError()
        : this(ClassInjector.DerivedConstructorPointer<FoldedInsertError>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<InventoryError>(this);
    }

    public override string ToString()
    {
        return "Cannot insert when container is folded";
    }

    public override string GetLocalizedDescription()
    {
        return "Container is folded".Localized();
    }
}
