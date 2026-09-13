using System;
using FortRise;
using Microsoft.Xna.Framework.Graphics;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Acces au mod Upscale, quand il est installe.
  ///
  /// La forge en a besoin pour une seule raison : un dessin plus fin qu'un archer du jeu
  /// ne doit pas sortir plus grand. Upscale sait dessiner une texture fine a la taille
  /// d'un sprite normal, a condition qu'on lui dise laquelle et de combien.
  ///
  /// Sans Upscale, ou rendu HD coupe, la forge ramene elle-meme ses planches en x1 :
  /// l'archer garde sa taille, il perd seulement son detail.
  /// </summary>
  public static class UpscaleImport
  {
    private static IModInterop interop;
    private static IUpscaleHdApi api;

    /// <summary>
    /// Retient l'interop sans interroger : un mod ne peut pas en voir un autre depuis
    /// son constructeur. Voir PowerImport.Bind.
    /// </summary>
    public static void Bind(IModInterop modInterop)
    {
      interop = modInterop;
    }

    /// <summary>Resolue au premier besoin ; seul un succes est mis en cache.</summary>
    private static IUpscaleHdApi Api
    {
      get
      {
        if (api != null || interop == null)
        {
          return api;
        }

        try
        {
          api = interop.GetApi<IUpscaleHdApi>("Upscale");
        }
        catch (Exception)
        {
          // Absent, ou trop ancien pour exposer cette interface : la forge travaille
          // alors en x1, comme avant.
        }

        return api;
      }
    }

    private static IUpscaleTextureApi textureApi;

    /// <summary>La seconde interface, resolue et mise en cache de la meme facon.</summary>
    private static IUpscaleTextureApi TextureApi
    {
      get
      {
        if (textureApi != null || interop == null)
        {
          return textureApi;
        }

        try
        {
          textureApi = interop.GetApi<IUpscaleTextureApi>("Upscale");
        }
        catch (Exception)
        {
          // Upscale absent ou plus ancien : aucune texture n'est alors agrandie.
        }

        return textureApi;
      }
    }

    /// <summary>
    /// De combien une texture du jeu est agrandie : 1 sans Upscale, ou pour une texture
    /// qu'il n'a pas touchee.
    /// </summary>
    public static int TextureFactor(Texture2D texture)
    {
      try
      {
        return Math.Max(1, TextureApi?.GetTextureFactor(texture) ?? 1);
      }
      catch (Exception e)
      {
        Log.Info($"[Forge] Upscale ne dit pas la finesse d'une texture : {e.Message}");
        return 1;
      }
    }

    /// <summary>Finesse du rendu d'Upscale, ou 0 sans rendu HD.</summary>
    public static int HdFactor()
    {
      try
      {
        return Api?.GetHdFactor() ?? 0;
      }
      catch (Exception e)
      {
        Log.Info($"[Forge] Upscale ne dit pas sa finesse : {e.Message}");
        return 0;
      }
    }

    /// <summary>Confie a Upscale une texture fabriquee a ce nombre de texels par pixel.</summary>
    public static void MarkHd(Texture2D texture, int factor)
    {
      try
      {
        Api?.MarkHdTexture(texture, factor);
      }
      catch (Exception e)
      {
        Log.Error($"[Forge] texture non confiee a Upscale : {e.Message}");
      }
    }
  }
}
