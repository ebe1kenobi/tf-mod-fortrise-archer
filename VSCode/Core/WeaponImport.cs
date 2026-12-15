using System;
using FortRise;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Acces au mod Weapons, quand il est installe.
  ///
  /// Weapons tient la liste des armes ; Archer ne fait qu'enregistrer, par profil,
  /// laquelle a ete choisie. Meme partage que pour les pouvoirs (voir
  /// <see cref="PowerImport"/>) : Weapons peut ajouter des armes sans qu'Archer change.
  ///
  /// La dependance est optionnelle : sans Weapons, la rubrique WEAPON est grisee et
  /// dit ce qui manque.
  /// </summary>
  public static class WeaponImport
  {
    private static readonly string[] None = new string[0];

    private static IModInterop interop;
    private static IWeaponsModApi api;

    /// <summary>
    /// Retient de quoi interroger les autres mods, sans interroger : aucun autre mod
    /// n'est joignable depuis le constructeur. Voir <see cref="PowerImport.Bind"/>.
    /// </summary>
    public static void Bind(IModInterop modInterop)
    {
      interop = modInterop;
    }

    /// <summary>Resolue au premier besoin ; seuls les succes sont mis en cache.</summary>
    private static IWeaponsModApi Api
    {
      get
      {
        if (api != null || interop == null)
        {
          return api;
        }

        try
        {
          api = interop.GetApi<IWeaponsModApi>("Weapons");
        }
        catch (Exception)
        {
          // Mod absent, ou trop ancien pour exposer les armes : rubrique grisee.
        }

        return api;
      }
    }

    /// <summary>Vrai quand le mod Weapons repond : c'est ce qui active la rubrique.</summary>
    public static bool Available => Api != null;

    /// <summary>Les armes proposables, ou un tableau vide sans Weapons.</summary>
    public static string[] WeaponIds()
    {
      IWeaponsModApi weapons = Api;
      if (weapons == null)
      {
        return None;
      }

      try
      {
        return weapons.GetWeaponIds() ?? None;
      }
      catch (Exception ex)
      {
        Log.Info($"[Weapons] GetWeaponIds a echoue : {ex.Message}");
        return None;
      }
    }

    /// <summary>
    /// Libelle d'une arme. Rend l'identifiant tel quel si Weapons ne le connait pas :
    /// un profil enregistre avec une arme depuis retiree doit rester lisible.
    /// </summary>
    public static string TitleOf(string weaponId)
    {
      if (string.IsNullOrEmpty(weaponId))
      {
        return "";
      }

      IWeaponsModApi weapons = Api;
      if (weapons == null)
      {
        return weaponId;
      }

      try
      {
        string title = weapons.GetWeaponTitle(weaponId);
        return string.IsNullOrEmpty(title) ? weaponId : title;
      }
      catch (Exception ex)
      {
        Log.Info($"[Weapons] GetWeaponTitle a echoue : {ex.Message}");
        return weaponId;
      }
    }
  }
}
