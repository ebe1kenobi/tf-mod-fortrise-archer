using System;
using Microsoft.Xna.Framework;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// La finesse des planches d'un archer forge : celle du dessin, et celle du jeu.
  ///
  /// **Deux nombres, qu'il ne faut pas confondre.** Le dessin a sa finesse propre - un
  /// Mario dessine deux fois plus fin qu'un archer d'origine est en x2 - et c'est un
  /// reglage de l'archer (<see cref="ForgeDesign.ArtScale"/>). Le jeu, lui, en accepte
  /// une qui depend de la session : x1 sans Upscale, la finesse du rendu avec. La forge
  /// assemble tout dans la premiere, puis ramene les planches a la seconde.
  ///
  /// **Une seule version par session, et c'est suffisant.** La finesse d'Upscale est
  /// figee au lancement, et les planches sont fabriquees a l'essai de l'archer : il n'y
  /// a jamais qu'une cible a la fois.
  /// </summary>
  public static class ForgeResolution
  {
    /// <summary>
    /// La plus haute finesse de rendu qu'Upscale propose : un dessin plus fin n'aurait
    /// jamais l'occasion de s'afficher tel quel. L'apercu des menus n'est pas une limite,
    /// il reduit de moitie en moitie ce qui ne tient pas.
    /// </summary>
    public const int MaxArtScale = 6;

    /// <summary>
    /// La finesse a laquelle fabriquer les planches d'un dessin, dans cette session.
    ///
    /// Jamais plus fine que le dessin : grossir un dessin x2 pour un rendu x3 n'ajoute
    /// aucun detail, et Upscale sait tres bien afficher une texture x2 dans un rendu x3.
    /// Jamais plus fine que le rendu non plus : le surplus serait perdu a l'ecran.
    /// </summary>
    public static int Target(int artScale)
    {
      if (artScale <= 1)
      {
        return 1;
      }

      int hd = UpscaleImport.HdFactor();

      return hd <= 1 ? 1 : Math.Min(artScale, hd);
    }

    /// <summary>
    /// Ramene toutes les planches d'un archer a <paramref name="texel"/> texels par pixel
    /// du jeu, en place. Rend le meme objet.
    ///
    /// Les pieces reprises au jeu - arc, viseur, gemmes - n'y passent pas : elles sont
    /// lues dans l'atlas en x1 et le restent.
    /// </summary>
    public static ForgeArt Fit(ForgeArt art, int texel)
    {
      if (art == null || texel < 1 || texel == art.Texel)
      {
        return art;
      }

      int from = art.Texel;

      art.Body = Resample(art.Body, from, texel);
      art.BodyRed = Resample(art.BodyRed, from, texel);
      art.BodyBlue = Resample(art.BodyBlue, from, texel);

      art.Corpse = Resample(art.Corpse, from, texel);
      art.CorpseRed = Resample(art.CorpseRed, from, texel);
      art.CorpseBlue = Resample(art.CorpseBlue, from, texel);
      art.CorpseFlash = Resample(art.CorpseFlash, from, texel);

      art.HeadNoHat = Resample(art.HeadNoHat, from, texel);
      art.HeadNoHatRed = Resample(art.HeadNoHatRed, from, texel);
      art.HeadNoHatBlue = Resample(art.HeadNoHatBlue, from, texel);
      art.HeadNormal = Resample(art.HeadNormal, from, texel);
      art.HeadNormalRed = Resample(art.HeadNormalRed, from, texel);
      art.HeadNormalBlue = Resample(art.HeadNormalBlue, from, texel);
      art.HeadCrown = Resample(art.HeadCrown, from, texel);
      art.HeadCrownRed = Resample(art.HeadCrownRed, from, texel);
      art.HeadCrownBlue = Resample(art.HeadCrownBlue, from, texel);

      art.Statue = Resample(art.Statue, from, texel);
      art.PortraitJoined = Resample(art.PortraitJoined, from, texel);
      art.PortraitNotJoined = Resample(art.PortraitNotJoined, from, texel);
      art.PortraitWin = Resample(art.PortraitWin, from, texel);
      art.PortraitLose = Resample(art.PortraitLose, from, texel);

      art.Hat = Resample(art.Hat, from, texel);
      art.HatRed = Resample(art.HatRed, from, texel);
      art.HatBlue = Resample(art.HatBlue, from, texel);

      // Exact : le cadre a ete arrondi a un multiple de la finesse du dessin, ancre
      // comprise (voir ForgeCompose.FrameOf). Aucune image ne deborde sur sa voisine.
      ForgeFrame frame = art.Frame;
      art.Frame = new ForgeFrame(
          frame.Width * texel / from, frame.Height * texel / from,
          frame.OriginX * texel / from, frame.OriginY * texel / from);

      art.Texel = texel;
      return art;
    }

    private static ForgeImage Resample(ForgeImage image, int from, int to)
    {
      if (image == null)
      {
        return null;
      }

      var size = new Point(image.Width, image.Height);
      Color[] pixels = ForgePixels.Resample(image.Pixels, ref size, from, to);

      var result = new ForgeImage(size.X, size.Y);
      Array.Copy(pixels, result.Pixels, result.Pixels.Length);
      return result;
    }
  }
}
