// ReSharper disable UnassignedField.Global

using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using Newtonsoft.Json;

namespace Foldables.Models.Templates;

public class FoldableVestTemplate(IntPtr pointer) : ChestRigTemplate(pointer), IExtendedFoldableComponentTemplate
{
    public Il2CppValueField<bool> Foldable;

    [Il2Cpp<JsonPropertyAttribute>("FoldedSlot")]
    private Il2CppStringField _foldedSlot;

    [Il2Cpp<JsonPropertyAttribute>("SizeReduceRight")]
    private Il2CppValueField<int> _sizeReduceRight;

    [Il2Cpp<JsonPropertyAttribute>("SizeReduceDown")]
    private Il2CppValueField<int> _sizeReduceDown;

    [Il2Cpp<JsonPropertyAttribute>("FoldingTime")]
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
