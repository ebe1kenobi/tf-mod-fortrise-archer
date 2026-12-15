using System;
using FortRise;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Acces au mod Arcade, quand il est installe : la liste des fatalities a proposer
  /// dans la fiche d'un profil. Arcade tient la liste ; Archer ne retient que le choix
  /// du profil. Sans Arcade, la rubrique FATALITY est grisee.
  /// </summary>
  public static class ArcadeImport
  {
    private static IModInterop interop;
    private static IArcadeFatalityApi api;

    /// <summary>Retient l'interop sans interroger : voir PowerImport.Bind.</summary>
    public static void Bind(IModInterop modInterop)
    {
      interop = modInterop;
    }

    private static IArcadeFatalityApi Api
    {
      get
      {
        if (api != null || interop == null)
        {
          return api;
        }

        try
        {
          api = interop.GetApi<IArcadeFatalityApi>("Arcade");
        }
        catch (Exception)
        {
          // Arcade absent ou trop ancien : rubrique grisee.
        }

        return api;
      }
    }

    public static bool Available => Api != null;

    public static string[] FatalityNames()
    {
      try
      {
        return Api?.GetFatalityNames() ?? Array.Empty<string>();
      }
      catch (Exception e)
      {
        Log.Error($"[Fatality] liste d'Arcade illisible : {e.Message}");
        return Array.Empty<string>();
      }
    }
  }
}
