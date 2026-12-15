namespace TFModFortRiseArcher;

/// <summary>
/// Les fatalities choisies dans la fiche d'un profil, lues par le mod Arcade. Une
/// interface A PART des autres : le proxy de l'interop se construit sur la forme des
/// membres, un Arcade qui ne la connait pas ne perd rien du reste.
/// </summary>
public interface IProfilesFatalityApi
{
  /// <summary>Noms des fatalities du profil de cet emplacement ; vide = reglages d'Arcade.</summary>
  string[] GetProfileFatalities(int playerIndex);
}
