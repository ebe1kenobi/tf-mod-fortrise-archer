namespace TFModFortRiseArcher;

/// <summary>
/// Faire jouer a un autre mod un son attache a un profil - le mod Arcade s'en sert pour
/// la replique des emotes (evenement EMOTE).
///
/// Interface a part, comme les autres ajouts : l'interop construit son proxy sur la
/// forme des membres, et un appelant qui declarerait un membre absent de la version
/// installee n'obtiendrait plus rien.
/// </summary>
public partial interface IProfilesSoundApi
{
  /// <summary>
  /// Joue un des sons de l'evenement (tire au hasard s'il y en a plusieurs) pour le
  /// profil rattache a cet emplacement, a hauteur normale. Faux s'il n'y a ni profil
  /// ni son : l'appelant reste alors silencieux ou joue le sien.
  /// </summary>
  bool PlayProfileSound(int playerIndex, string soundEvent);
}
