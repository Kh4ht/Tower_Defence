using System;
using KH;
using UnityEngine;

public class MasterMaterialController : IController
{
    #region FIELDS █████████████████████████████████████████████████████████████████████████████████████████████

    private readonly Renderer rend;
    private readonly MaterialPropertyBlock block;
    // private readonly Material masterMaterial;

    #endregion
    #region UNITY EVENT FUNCTIONS ██████████████████████████████████████████████████████████████████████████████

// #if UNITY_EDITOR
//     void OnValidate()
//     {
//         if (!rend)
//             rend = GetComponent<Renderer>();

//         if (masterMaterial && rend.sharedMaterial != masterMaterial)
//             rend.sharedMaterial = masterMaterial;
//     }
// #endif

    #endregion
    #region PRIVATE METHODS ████████████████████████████████████████████████████████████████████████████████████

    public MasterMaterialController(Renderer renderer, Material masterMaterial)
    {
        rend = renderer;
        block = new MaterialPropertyBlock();

        if (masterMaterial != null)
            rend.sharedMaterial = masterMaterial;
    }

    private void SetFloat(int id, float value)
    {
        rend.GetPropertyBlock(block);
        block.SetFloat(id, value);
        rend.SetPropertyBlock(block);
    }

    private void SetInt(int id, int value)
    {
        rend.GetPropertyBlock(block);
        block.SetInt(id, value);
        rend.SetPropertyBlock(block);
    }

    private void SetColor(int id, Color value)
    {
        rend.GetPropertyBlock(block);
        block.SetColor(id, value);
        rend.SetPropertyBlock(block);
    }

    #endregion
    #region PUBLIC METHODS █████████████████████████████████████████████████████████████████████████████████████

    // Default parameters (amount) = off / disabled

    #region CONTRAST
    private static readonly int ContrastAmount = Shader.PropertyToID("_ContrastAmount");
    public void SetConstrast(float amount = 1f)
    {
        SetFloat(ContrastAmount, amount);
    }
    #endregion

    #region BRIGHTNESS
    private static readonly int BrightnessAmount = Shader.PropertyToID("_BrightnessAmount");
    public void SetBrightness(float amount = 0f)
    {
        SetFloat(BrightnessAmount, amount);
    }
    #endregion

    #region NEGATIVE
    private static readonly int NegativeAmount = Shader.PropertyToID("_NegativeAmount");
    public void SetNegative(float amount = 0f)
    {
        SetFloat(NegativeAmount, amount);
    }
    #endregion

    #region SATURATION
    private static readonly int SaturationAmount = Shader.PropertyToID("_SaturationAmount");
    public void SetSaturation(float amount = 1f)
    {
        SetFloat(SaturationAmount, amount);
    }
    #endregion

    #region EMISSION MULTIPLIER
    private static readonly int EmissionMutiplier = Shader.PropertyToID("_EmissionMutiplier");
    public void SetEmissionMultiplier(float amount = 1f)
    {
        SetFloat(EmissionMutiplier, amount);
    }
    #endregion

    #region OUTLINE
    private static readonly int OutlineThickness = Shader.PropertyToID("_OutlineThickness");
    private static readonly int OutlineColor = Shader.PropertyToID("_OutlineColor");
    public void SetOutline(Color color, float thickness = 0f)
    {
        SetFloat(OutlineThickness, thickness);
        SetColor(OutlineColor, color);
    }
    #endregion
    #endregion
}
