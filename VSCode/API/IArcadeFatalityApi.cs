namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de l'interface publiee par le mod Arcade : la liste des fatalities a
/// proposer dans la fiche d'un profil. Meme regle que pour Weapons : ne rien declarer
/// ici que la version installee ne connaitrait pas.
/// </summary>
public interface IArcadeFatalityApi
{
  string[] GetFatalityNames();
}
