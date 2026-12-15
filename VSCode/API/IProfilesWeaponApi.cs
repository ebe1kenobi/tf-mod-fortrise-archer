namespace TFModFortRiseArcher;

/// <summary>
/// L'arme choisie dans un profil, pour le mod Weapons.
///
/// Interface a part, et non un membre de plus sur une existante : l'interop construit
/// son proxy sur la forme des membres, et un appelant qui declare un membre absent de
/// la version installee n'obtient plus rien du tout. Weapons la demande seule, et une
/// version d'Archer qui ne la connait pas lui rend simplement null.
/// </summary>
public partial interface IProfilesWeaponApi
{
  /// <summary>
  /// Identifiant de l'arme choisie dans le profil rattache a cet emplacement, ou la
  /// chaine vide s'il n'y a pas de profil ou qu'aucune arme n'a ete choisie.
  ///
  /// Ne rend jamais null : l'appelant retombe alors sur son propre defaut.
  /// </summary>
  string GetPlayerWeapon(int playerIndex);
}
