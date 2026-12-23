// ReSharper disable UnassignedField.Global

using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;

namespace Foldables.Models.Templates;

public class FoldableHelmetHeadSetTemplate(IntPtr pointer) : HelmetHeadSetTemplate(pointer), IExtendedFoldableComponentTemplate
{
    public Il2CppValueField<bool> Foldable;

    [Il2CppFieldName("FoldedSlot")]
    private Il2CppStringField _foldedSlot;

    [Il2CppFieldName("SizeReduceRight")]
    private Il2CppValueField<int> _sizeReduceRight;

    [Il2CppFieldName("SizeReduceDown")]
    private Il2CppValueField<int> _sizeReduceDown;

    [Il2CppFieldName("FoldingTime")]
    private Il2CppValueField<float> _foldingTime;

    public string FoldedSlot
    {
        get { return _foldedSlot; }
        set { _foldedSlot = value; }
    }

    public int SizeReduceRight
    {
        get { return _sizeReduceRight; }
        set { _sizeReduceRight = value; }
    }

    public int SizeReduceDown
    {
        get { return _sizeReduceDown; }
        set { _sizeReduceDown = value; }
    }

    public float FoldingTime
    {
        get { return _foldingTime; }
        set { _foldingTime = value; }
    }
}
