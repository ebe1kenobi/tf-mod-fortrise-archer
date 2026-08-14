namespace TFModFortRiseArcher;

/// <summary>
/// L'habillage de halo choisi dans un profil, pour le mod Power.
///
/// Interface a part, comme les deux pouvoirs et pour la meme raison : l'interop
/// construit son proxy sur la forme des membres, et un appelant qui declare un membre
/// absent de la version installee n'obtient plus rien du tout. Un mod Power anterieur,
/// qui ne connait que les pouvoirs, continue donc de fonctionner ; celui qui veut
/// l'habillage demande cette interface a part.
/// </summary>
public partial interface IProfilesAuraApi
{
  /// <summary>
  /// Identifiant de l'habillage du profil rattache a cet emplacement, ou la chaine
  /// vide s'il n'y a pas de profil ou qu'aucun habillage n'a ete choisi.
  ///
  /// Ne rend jamais null : l'appelant garde alors celui de son pouvoir.
  /// </summary>
  string GetPlayerAura(int playerIndex);
}
