using System;
using EFT.InventoryLogic;
using Foldables.Models.Templates;
using Il2CppInterop.Runtime.Injection;

namespace Foldables.Models;

public class ExtendedFoldableComponent : FoldableComponent
{
    public ExtendedFoldableComponent(IntPtr pointer)
        : base(pointer) { }

    private readonly IExtendedFoldableComponentTemplate _extendedTemplate;

    public int SizeReduceDown => _extendedTemplate.SizeReduceDown;
    public float FoldingTime => _extendedTemplate.FoldingTime;

    protected ExtendedFoldableComponent(IntPtr pointer, Item item, IExtendedFoldableComponentTemplate template)
        : base(pointer)
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<FoldableComponent>(this, item, template);
    }

    public ExtendedFoldableComponent(Item item, IExtendedFoldableComponentTemplate template)
        : this(ClassInjector.DerivedConstructorPointer<ExtendedFoldableComponent>(), item, template)
    {
        _extendedTemplate = template;
    }
}
