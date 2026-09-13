using Microsoft.Xna.Framework.Graphics;

namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de la seconde interface du mod Upscale : de combien une texture est
/// agrandie.
///
/// Separee de <see cref="IUpscaleHdApi"/> pour la meme raison qu'elle l'est chez
/// Upscale : un membre absent de la version installee ferait echouer tout le proxy.
/// </summary>
public interface IUpscaleTextureApi
{
  /// <summary>Texels par pixel du monde : 1 pour une texture ordinaire.</summary>
  int GetTextureFactor(Texture2D texture);
}
