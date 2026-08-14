using System;
using FortRise;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Acces au mod Power, quand il est installe.
  ///
  /// Aura tient la liste des pouvoirs ; Profiles ne fait qu'enregistrer, par profil,
  /// lequel a ete choisi. Cette separation permet a Aura d'en ajouter sans que
  /// Profiles change, et evite d'ecrire ici des noms de pouvoirs en dur.
  ///
  /// La dependance est optionnelle : sans Aura installe, la rubrique POUVOIR
  /// n'apparait pas dans la fiche d'un profil et rien d'autre ne change.
  /// </summary>
  public static class PowerImport
  {
    private static readonly string[] None = new string[0];

    private static IModInterop interop;
    private static IPowerModApi api;
    private static IPowerAuraApi apiAura;

    /// <summary>
    /// Retient de quoi interroger les autres mods. On ne peut PAS resoudre l'API
    /// ici : ModuleManager n'inscrit un mod dans son annuaire qu'APRES avoir
    /// execute son constructeur, donc au moment ou celui de Profiles tourne, aucun
    /// autre mod n'est encore joignable - pas meme un mod charge avant lui.
    /// </summary>
    public static void Bind(IModInterop modInterop)
    {
      interop = modInterop;
    }

    /// <summary>
    /// Resolue au premier besoin, c'est-a-dire a l'ouverture d'une fiche de profil,
    /// longtemps apres que tous les mods sont charges. Mise en cache seulement en
    /// cas de succes : une tentative infructueuse ne coute qu'une recherche dans un
    /// dictionnaire et ne doit pas condamner les suivantes.
    /// </summary>
    private static IPowerModApi Api
    {
      get
      {
        if (api != null)
        {
          return api;
        }

        if (interop == null)
        {
          return null;
        }

        try
        {
          api = interop.GetApi<IPowerModApi>("Power");
        }
        catch (Exception)
        {
          // Mod absent, ou installe sans exposer cette interface : la rubrique
          // POWER n'apparait pas, ce qui est exactement le comportement voulu.
        }

        return api;
      }
    }

    /// <summary>
    /// La liste des habillages, demandee a part. Un mod Power anterieur ne la connait
    /// pas : la rubrique AURA ne s'affiche alors pas, et les pouvoirs continuent de
    /// fonctionner - ce qui n'aurait pas ete le cas en ajoutant ces methodes a
    /// l'interface des pouvoirs.
    /// </summary>
    private static IPowerAuraApi ApiAura
    {
      get
      {
        if (apiAura != null)
        {
          return apiAura;
        }

        if (interop == null)
        {
          return null;
        }

        try
        {
          apiAura = interop.GetApi<IPowerAuraApi>("Power");
        }
        catch (Exception)
        {
          // Mod absent, ou trop ancien pour connaitre les habillages.
        }

        return apiAura;
      }
    }

    /// <summary>Vrai quand Aura repond : c'est ce qui decide d'afficher la rubrique.</summary>
    public static bool Available => Api != null;

    /// <summary>Vrai quand le mod Power sait proposer des habillages.</summary>
    public static bool AuraAvailable => ApiAura != null;

    /// <summary>Les habillages proposables, ou un tableau vide.</summary>
    public static string[] AuraIds()
    {
      IPowerAuraApi auras = ApiAura;
      if (auras == null)
      {
        return None;
      }

      try
      {
        return auras.GetAuraIds() ?? None;
      }
      catch (Exception ex)
      {
        Log.Info($"[Power] GetAuraIds a echoue : {ex.Message}");
        return None;
      }
    }

    /// <summary>
    /// Libelle d'un habillage. Rend l'identifiant tel quel s'il est inconnu : un
    /// profil enregistre avec un habillage depuis retire doit rester lisible.
    /// </summary>
    public static string AuraTitleOf(string auraId)
    {
      if (string.IsNullOrEmpty(auraId))
      {
        return "";
      }

      IPowerAuraApi auras = ApiAura;
      if (auras == null)
      {
        return auraId;
      }

      try
      {
        string title = auras.GetAuraTitle(auraId);
        return string.IsNullOrEmpty(title) ? auraId : title;
      }
      catch (Exception ex)
      {
        Log.Info($"[Power] GetAuraTitle a echoue : {ex.Message}");
        return auraId;
      }
    }

    /// <summary>Les pouvoirs proposables, ou un tableau vide sans Aura.</summary>
    public static string[] PowerIds()
    {
      IPowerModApi aura = Api;
      if (aura == null)
      {
        return None;
      }

      try
      {
        return aura.GetPowerIds() ?? None;
      }
      catch (Exception ex)
      {
        Log.Info($"[Aura] GetPowerIds a echoue : {ex.Message}");
        return None;
      }
    }

    /// <summary>
    /// Libelle d'un pouvoir. Rend l'identifiant tel quel si Aura ne le connait pas :
    /// un profil enregistre avec un pouvoir depuis retire doit rester lisible.
    /// </summary>
    public static string TitleOf(string powerId)
    {
      if (string.IsNullOrEmpty(powerId))
      {
        return "";
      }

      IPowerModApi aura = Api;
      if (aura == null)
      {
        return powerId;
      }

      try
      {
        string title = aura.GetPowerTitle(powerId);
        return string.IsNullOrEmpty(title) ? powerId : title;
      }
      catch (Exception ex)
      {
        Log.Info($"[Aura] GetPowerTitle a echoue : {ex.Message}");
        return powerId;
      }
    }
  }
}
