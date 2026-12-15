namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de l'interface publiee par le mod Weapons.
///
/// Elle n'a pas a etre partagee : l'interop de FortRise construit son proxy sur la
/// FORME des membres, pas sur le type. Il suffit que les signatures correspondent a
/// celles de <c>TFModFortRiseWeapons.IWeaponsModApi</c> - et de ne rien declarer ici
/// que la version installee ne connaitrait pas, sous peine de perdre tout le proxy.
/// </summary>
public partial interface IWeaponsModApi
{
  /// <summary>Identifiants des armes, dans l'ordre ou les proposer.</summary>
  string[] GetWeaponIds();

  /// <summary>Libelle affichable d'une arme.</summary>
  string GetWeaponTitle(string weaponId);
}
