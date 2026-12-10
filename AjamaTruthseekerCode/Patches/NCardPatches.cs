using AjamaTruthseeker.AjamaTruthseekerCode.Systems;
using AjamaTruthseeker.AjamaTruthseekerCode.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace AjamaTruthseeker.AjamaTruthseekerCode.Patches;

[HarmonyPatch(typeof(NCard))]
public static class NCardPatches
{
    [HarmonyPatch(nameof(NCard._Ready))]
    [HarmonyPostfix]
    public static void ReadyPostfix(NCard __instance)
    {
        // I just have to hope no one's adding something as a child of Frame or AncientBorderGlassOverlay and /not/ wanting it clipped
        var obscuredNormalOverlay = PreloadManager.Cache.GetScene("res://AjamaTruthseeker/scenes/obscured_card_overlay.tscn")
            .Instantiate<TextureRect>();
        var obscuredAncientOverlay = PreloadManager.Cache.GetScene("res://AjamaTruthseeker/scenes/obscured_card_overlay.tscn")
            .Instantiate<TextureRect>();
        var ancientMask = PreloadManager.Cache.GetScene("res://AjamaTruthseeker/scenes/obscured_card_ancient_mask.tscn")
            .Instantiate<TextureRect>();

        __instance._frame.AddChildSafely(obscuredNormalOverlay);
        __instance._frame.ClipChildren = CanvasItem.ClipChildrenMode.AndDraw;
        obscuredNormalOverlay.Visible = false;
        
        __instance.Body.AddChildSafely(ancientMask);
        __instance.Body.MoveChildSafely(ancientMask, __instance._ancientBorder.GetIndex());
        ancientMask.Size = new Vector2(590.545f, 832.01f);
        ancientMask.Position = new Vector2(-148.465f, -210.71f);
        
        ancientMask.AddChildSafely(obscuredAncientOverlay);
        ancientMask.Visible = false;
    }
    
    [HarmonyPatch(nameof(NCard.UpdateVisuals))]
    [HarmonyPostfix]
    public static void UpdateVisualsPostfix(NCard __instance)
    {
        Proven.UpdateCheckmark(__instance);
        
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        TextureRect? obscuredNormalOverlay = __instance._frame?.GetNodeOrNull<TextureRect>("AjamaTruthseekerObscured");
        
        // ReSharper disable once ConditionalAccessQualifierIsNonNullableAccordingToAPIContract
        TextureRect? obscuredAncientOverlay = __instance.Body?.GetNodeOrNull<TextureRect>("AjamaTruthseekerObscuredMask");

        bool shouldBeVisible = __instance.Model != null &&
                               __instance.Model.Keywords.Contains(MyEnums.Obscured);

        obscuredNormalOverlay?.Visible = shouldBeVisible;
        obscuredAncientOverlay?.Visible = shouldBeVisible; // Currently renders for non-Ancient cards too because of the removal of the separate Ancient Glass node, but I kinda like the image being slightly obscured too? Might change my mind and throw in && __instance.Model?.Rarity == CardRarity.Ancient
    }
    
    [HarmonyPatch(nameof(NCard.Reload))]
    [HarmonyPostfix]
    public static void ReloadPostfix(NCard __instance)
    {
        Proven.UpdateCheckmark(__instance);
    }
}