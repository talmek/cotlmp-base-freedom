using System;
using UnityEngine;

namespace COTLMP.BaseFreedom.Coop;

/// <summary>
/// Runtime-generated sprites shared by every cooperative overlay (ping markers, offscreen arrows,
/// ownership badges).
///
/// The game ships no asset this mod is allowed to depend on, so the shapes are drawn once into
/// small textures and cached statically. A texture is never created per ping, per frame or per
/// scene: <see cref="Dispose"/> is the only thing that frees them, and it runs at plugin unload.
/// </summary>
internal static class CoopMarkerVisual
{
    private const int TextureSize = 64;

    private static Sprite? _diamond;
    private static Sprite? _arrow;
    private static Sprite? _rounded;
    private static Texture2D? _diamondTexture;
    private static Texture2D? _arrowTexture;
    private static Texture2D? _roundedTexture;

    /// <summary>Player 1 accent. Documented palette; also used by the ownership badges.</summary>
    internal static readonly Color Player1Color = new(0.30f, 0.72f, 1.00f, 1.0f);

    /// <summary>Player 2 accent.</summary>
    internal static readonly Color Player2Color = new(1.00f, 0.62f, 0.26f, 1.0f);

    internal static Color ColorFor(CoopPlayerSlot slot)
    {
        return slot == CoopPlayerSlot.Player2 ? Player2Color : Player1Color;
    }

    /// <summary>Diamond marker used for the world ping.</summary>
    internal static Sprite? Diamond => _diamond ??= BuildSprite(ref _diamondTexture, DiamondMask);

    /// <summary>Triangle used for the offscreen direction arrow.</summary>
    internal static Sprite? Arrow => _arrow ??= BuildSprite(ref _arrowTexture, ArrowMask);

    /// <summary>Rounded rectangle used as the ownership badge background.</summary>
    internal static Sprite? Rounded => _rounded ??= BuildSprite(ref _roundedTexture, RoundedMask);

    private static Sprite? BuildSprite(ref Texture2D? cache, Func<float, float, float> mask)
    {
        if (cache != null)
        {
            return Sprite.Create(
                cache,
                new Rect(0.0f, 0.0f, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f));
        }

        try
        {
            Texture2D texture = new(TextureSize, TextureSize, TextureFormat.RGBA32, mipChain: false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            for (int y = 0; y < TextureSize; y++)
            {
                for (int x = 0; x < TextureSize; x++)
                {
                    // Normalised to [-1, 1] so the masks are resolution independent.
                    float nx = (x + 0.5f) / TextureSize * 2.0f - 1.0f;
                    float ny = (y + 0.5f) / TextureSize * 2.0f - 1.0f;
                    float alpha = Mathf.Clamp(mask(nx, ny), 0.0f, 1.0f);
                    texture.SetPixel(x, y, new Color(1.0f, 1.0f, 1.0f, alpha));
                }
            }

            texture.Apply(updateMipmaps: false);
            cache = texture;

            return Sprite.Create(
                texture,
                new Rect(0.0f, 0.0f, TextureSize, TextureSize),
                new Vector2(0.5f, 0.5f));
        }
        catch
        {
            return null;
        }
    }

    // Filled diamond with a soft edge.
    private static float DiamondMask(float x, float y)
    {
        float distance = Mathf.Abs(x) + Mathf.Abs(y);
        return Mathf.Clamp((0.92f - distance) / 0.12f, 0.0f, 1.0f);
    }

    // Upward triangle, used rotated toward the offscreen player.
    private static float ArrowMask(float x, float y)
    {
        if (y > 0.85f || y < -0.85f)
        {
            return 0.0f;
        }

        float halfWidth = Mathf.Clamp((0.85f - y) * 0.6f, 0.0f, 0.85f);
        return Mathf.Clamp((halfWidth - Mathf.Abs(x)) / 0.12f, 0.0f, 1.0f);
    }

    // Rounded rectangle used behind the P1/P2 label.
    private static float RoundedMask(float x, float y)
    {
        const float radius = 0.45f;
        float dx = Mathf.Max(Mathf.Abs(x) - (0.92f - radius), 0.0f);
        float dy = Mathf.Max(Mathf.Abs(y) - (0.92f - radius), 0.0f);
        float distance = Mathf.Sqrt((dx * dx) + (dy * dy));
        return Mathf.Clamp((radius - distance) / 0.08f, 0.0f, 1.0f);
    }

    /// <summary>Frees the cached textures. Only called at plugin unload.</summary>
    internal static void Dispose()
    {
        DestroyTexture(ref _diamondTexture);
        DestroyTexture(ref _arrowTexture);
        DestroyTexture(ref _roundedTexture);
        _diamond = null;
        _arrow = null;
        _rounded = null;
    }

    private static void DestroyTexture(ref Texture2D? texture)
    {
        if (texture == null)
        {
            return;
        }

        try
        {
            UnityEngine.Object.Destroy(texture);
        }
        catch
        {
        }

        texture = null;
    }
}
