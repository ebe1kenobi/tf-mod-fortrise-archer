using System;
using FortRise;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Acces au mod LoaderAI, quand il est installe.
  ///
  /// LoaderAI tient la liste des agents ; Archer ne fait qu'enregistrer, par profil,
  /// lequel doit piloter l'archer. Cette separation est ce qui permet a une IA d'avoir
  /// des pouvoirs, un nom, des sons et des couleurs : elle n'est plus un mode de
  /// controle a part, c'est un profil comme un autre dont le pilote n'est pas humain.
  ///
  /// Elle ouvre aussi la porte a plusieurs IA, ou a plusieurs niveaux de difficulte
  /// d'une meme IA : ce sont des types de plus dans la liste, et rien ici ne change.
  ///
  /// La dependance est optionnelle : sans LoaderAI, la rubrique reste grisee sur HUMAN.
  /// </summary>
  public static class AiImport
  {
    /// <summary>Le pilote par defaut. Meme chaine que dans LoaderAI.</summary>
    public const string Human = "HUMAN";

    private static readonly string[] None = new string[0];

    private static IModInterop interop;
    private static ILoaderAIAgentsApi api;

    /// <summary>
    /// Retient de quoi interroger les autres mods. On ne peut PAS resoudre l'API ici :
    /// ModuleManager n'inscrit un mod dans son annuaire qu'APRES avoir execute son
    /// constructeur, donc au moment ou celui d'Archer tourne, aucun autre mod n'est
    /// encore joignable - pas meme un mod charge avant lui.
    /// </summary>
    public static void Bind(IModInterop modInterop)
    {
      interop = modInterop;
    }

    /// <summary>
    /// Resolue au premier besoin. Mise en cache seulement en cas de succes : une
    /// tentative infructueuse ne coute qu'une recherche dans un dictionnaire et ne doit
    /// pas condamner les suivantes - un mod d'IA peut s'enregistrer apres nous.
    /// </summary>
    private static ILoaderAIAgentsApi Api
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
          api = interop.GetApi<ILoaderAIAgentsApi>("LoaderAI");
        }
        catch (Exception)
        {
          // Mod absent, ou trop ancien pour connaitre cette interface.
        }

        return api;
      }
    }

    /// <summary>
    /// Vrai quand LoaderAI repond ET qu'au moins un agent est installe.
    ///
    /// Les deux conditions comptent : LoaderAI seul ne pilote rien, c'est un mod d'IA
    /// qui apporte les agents. Sans agent, la rubrique reste sur HUMAN et grisee.
    /// </summary>
    public static bool Available => Types().Length > 0;

    /// <summary>Les types d'agents installes, ou un tableau vide.</summary>
    public static string[] Types()
    {
      ILoaderAIAgentsApi loader = Api;

      if (loader == null)
      {
        Explain("LoaderAI ne repond pas : mod absent, desactive, ou trop ancien "
            + "pour cette interface");
        return None;
      }

      try
      {
        string[] types = loader.GetAgentTypes() ?? None;

        if (types.Length == 0)
        {
          Explain("LoaderAI repond mais n'a AUCUN agent : il faut un mod d'IA "
              + "installe et actif, comme Jimmy ou Nova");
        }

        return types;
      }
      catch (Exception ex)
      {
        Log.Info($"[AI] GetAgentTypes a echoue : {ex.Message}");
        return None;
      }
    }

    private static bool explained;

    /// <summary>
    /// Dit UNE FOIS pourquoi la rubrique de controle reste grisee.
    ///
    /// Sans cela, l'ecran de profil affiche "HUMAN (NO AI MOD)" et rien ne distingue
    /// les deux causes possibles - LoaderAI muet, ou LoaderAI sans agent. Ce sont deux
    /// choses a corriger differemment, et l'ecran les confond. La rubrique est lue a
    /// chaque image, d'ou le verrou.
    /// </summary>
    private static void Explain(string why)
    {
      if (explained)
      {
        return;
      }

      explained = true;
      Log.Info("[AI] controle grise : " + why);
    }

    /// <summary>
    /// Branche cet emplacement sur le pilote demande. Chaine vide = humain.
    ///
    /// Appelee au moment ou un profil est rattache a un emplacement, et non a
    /// l'ouverture de la fiche : c'est le RATTACHEMENT qui decide qui joue, pas
    /// l'edition du profil.
    /// </summary>
    public static void Apply(int playerIndex, string type)
    {
      ILoaderAIAgentsApi loader = Api;
      if (loader == null)
      {
        return;
      }

      try
      {
        loader.SetPlayerType(playerIndex, string.IsNullOrEmpty(type) ? Human : type);
      }
      catch (Exception ex)
      {
        Log.Info($"[AI] SetPlayerType({playerIndex}) a echoue : {ex.Message}");
      }
    }
  }
}
