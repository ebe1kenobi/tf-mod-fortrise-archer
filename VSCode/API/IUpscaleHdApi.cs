using Microsoft.Xna.Framework.Graphics;

namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de l'interface publiee par le mod Upscale.
///
/// Meme regle que pour Power : l'interop de FortRise construit son proxy sur la FORME
/// des membres, et un membre absent de la version installee ferait echouer TOUT le
/// proxy. On s'en tient donc au strict necessaire.
/// </summary>
public interface IUpscaleHdApi
{
  /// <summary>Finesse du rendu en service, ou 0 quand le rendu HD n'est pas en place.</summary>
  int GetHdFactor();

  /// <summary>
  /// Declare qu'une texture porte ce nombre de texels par pixel du monde. Ses sprites
  /// donnent alors leurs tailles d'images en texels et leurs origines en pixels du monde.
  /// </summary>
  void MarkHdTexture(Texture2D texture, int factor);
}
