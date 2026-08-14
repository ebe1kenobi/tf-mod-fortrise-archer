namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de l'interface des habillages publiee par le mod Power.
///
/// Separee de <see cref="IPowerModApi"/> et non fondue dedans : l'interop construit
/// son proxy sur la FORME des membres, donc declarer ces methodes sur l'interface des
/// pouvoirs ferait echouer TOUT le proxy face a un mod Power anterieur - on perdrait
/// la liste des pouvoirs en voulant celle des habillages. Demandee a part, elle rend
/// simplement null et la rubrique AURA ne s'affiche pas.
/// </summary>
public partial interface IPowerAuraApi
{
  /// <summary>Identifiants des habillages disponibles, dans l'ordre ou les proposer.</summary>
  string[] GetAuraIds();

  /// <summary>Libelle affichable d'un habillage.</summary>
  string GetAuraTitle(string auraId);
}
