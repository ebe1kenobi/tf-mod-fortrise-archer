using System.Collections.Generic;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Quel profil joue sur quel emplacement joueur.
  ///
  /// Rempli sur l'ecran de selection des archers et lu ensuite par tout ce qui a
  /// besoin de savoir "qui est P1" : les sons, et plus tard les portraits et les
  /// palettes. C'est le seul point ou la question se pose, d'ou une table statique
  /// plutot qu'un passage de parametre a travers des classes du jeu qu'on ne
  /// controle pas.
  ///
  /// La table est volontairement conservee d'une partie a l'autre : revenir au
  /// rollcall doit retrouver les profils du tour precedent.
  /// </summary>
  public static class ProfileAssignment
  {
    private static readonly Dictionary<int, ProfileData> assigned = new Dictionary<int, ProfileData>();

    public static ProfileData Get(int playerIndex)
    {
      assigned.TryGetValue(playerIndex, out ProfileData profile);

      // Un profil supprime depuis le menu ne doit pas continuer a valoir pour un
      // joueur : la table garde une reference que la liste ne connait plus.
      if (profile != null && !ProfileStorage.Profiles.Contains(profile))
      {
        assigned.Remove(playerIndex);
        return null;
      }

      return profile;
    }

    public static void Set(int playerIndex, ProfileData profile)
    {
      if (profile == null)
      {
        assigned.Remove(playerIndex);

        // Plus de profil : l'emplacement revient a son humain. Sans ce retour, un
        // emplacement ou l'on vient de retirer un profil d'IA resterait pilote par
        // elle, et le joueur ne reprendrait jamais la main.
        AiImport.Apply(playerIndex, AiImport.Human);
        return;
      }

      assigned[playerIndex] = profile;

      // C'est ICI que l'IA se branche, et pas dans la fiche du profil : c'est le
      // RATTACHEMENT a un emplacement qui decide qui joue. Editer un profil ne doit
      // pas changer qui tient la manette, et le meme profil rattache ailleurs doit
      // emmener son pilote avec lui.
      //
      // Sans agent, ou sans mod d'IA, Apply remet simplement l'humain.
      AiImport.Apply(playerIndex, profile.Ai);
    }

    public static string NameOf(int playerIndex)
    {
      return Get(playerIndex)?.Name ?? "";
    }

    /// <summary>
    /// Indique si un profil est deja pris par un autre joueur, pour ne pas le
    /// proposer deux fois sur le meme ecran.
    /// </summary>
    public static bool TakenByOther(ProfileData profile, int playerIndex)
    {
      foreach (var pair in assigned)
      {
        if (pair.Key != playerIndex && ReferenceEquals(pair.Value, profile))
        {
          return true;
        }
      }

      return false;
    }
  }
}
