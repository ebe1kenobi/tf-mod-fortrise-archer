namespace TFModFortRiseArcher;

/// <summary>
/// Copie locale de l'interface des agents publiee par le mod LoaderAI.
///
/// Demandee a part de tout le reste : l'interop construit son proxy sur la FORME des
/// membres, et un LoaderAI anterieur qui ne connaitrait pas ces methodes ferait echouer
/// le proxy entier. Ici, il rend simplement null et la rubrique CONTROL reste grisee.
/// </summary>
public partial interface ILoaderAIAgentsApi
{
  /// <summary>Les types d'agents installes, dans l'ordre ou les proposer.</summary>
  string[] GetAgentTypes();

  /// <summary>Met cet emplacement sous le controle de ce type, ou de l'humain.</summary>
  bool SetPlayerType(int playerIndex, string type);

  /// <summary>Le type qui pilote cet emplacement, ou "HUMAN".</summary>
  string GetPlayerType(int playerIndex);
}
