using System;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework.Input;
using Monocle;
using MonoMod.Utils;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// La manette qui APPUIE est celle qui assigne, et pas la premiere branchee.
  ///
  /// <b>Le capteur de FortRise ne regardait qu'une manette.</b> Quand on ne lui en
  /// designe aucune - ce qui est notre cas, une fiche de profil n'appartient a aucun
  /// emplacement de joueur - <c>GamepadInputListener.Update</c> parcourt les manettes,
  /// s'arrete a la PREMIERE branchee et ne lit plus qu'elle. On pouvait donc entrer dans
  /// l'ecran et s'y deplacer avec n'importe quelle manette, mais seule la premiere
  /// pouvait assigner un bouton : sur toutes les autres, l'ecran "PRESS ANY BUTTON"
  /// restait la sans jamais repondre.
  ///
  /// <b>Le bon critere n'est pas "laquelle est branchee" mais "laquelle parle".</b> Qui
  /// regle un profil le fait avec la manette qu'il a dans les mains, et c'est le seul
  /// indice disponible : l'ecran ne sait pas a quel joueur il appartient, justement
  /// parce qu'un profil n'appartient a personne tant qu'on ne l'a pas attribue.
  ///
  /// On ne touche RIEN quand une manette est designee : ce chemin-la est deja juste, et
  /// c'est celui qu'emploie l'ecran de configuration du jeu.
  /// </summary>
  public class MyGamepadListener : IHookable
  {
    /// <summary>
    /// Les boutons cherches, dans l'ordre du capteur d'origine.
    ///
    /// Recopie plutot que reutilisee : la liste vit dans le corps d'une methode de
    /// FortRise, il n'y a pas moyen de la lui demander. Elle ne bouge que si XNA ajoute
    /// des boutons, ce qui n'arrivera pas.
    /// </summary>
    private static readonly Buttons[] Watched =
    {
      Buttons.A, Buttons.B, Buttons.X, Buttons.Y,
      Buttons.Start,
      Buttons.RightShoulder, Buttons.RightTrigger,
      Buttons.LeftShoulder, Buttons.LeftTrigger,
      Buttons.Paddle1EXT, Buttons.Paddle2EXT, Buttons.Paddle3EXT, Buttons.Paddle4EXT,
    };

    public static void Load(IHarmony harmony)
    {
      Type listener = typeof(GamepadInputListener);

      var update = AccessTools.DeclaredMethod(listener, nameof(GamepadInputListener.Update));

      if (update == null)
      {
        Log.Error("[Controls] GamepadInputListener.Update introuvable : "
            + "seule la premiere manette pourra assigner");
        return;
      }

      harmony.Patch(update, prefix: new HarmonyMethod(typeof(MyGamepadListener), nameof(Update_prefix)));
    }

    /// <summary>Faux saute l'original : on a repondu a sa place.</summary>
    private static bool Update_prefix(GamepadInputListener __instance)
    {
      try
      {
        using var data = DynamicData.For(__instance);

        // Une manette designee : c'est le chemin du jeu, il est juste, on le laisse.
        if (data.Get("input") != null)
        {
          return true;
        }

        var onInput = data.Get("onInput") as Action<Buttons[]>;

        if (onInput == null)
        {
          return true;
        }

        for (int i = 0; i < MInput.XGamepads.Count; i++)
        {
          MInput.XGamepadData pad = MInput.XGamepads[i];

          if (pad == null || !pad.Attached)
          {
            continue;
          }

          foreach (Buttons button in Watched)
          {
            if (!pad.Pressed(button))
            {
              continue;
            }

            // L'ordre compte : on previent AVANT de se retirer, comme le fait
            // l'original. Le rappel rend la main au menu, et se retirer d'abord
            // detruirait l'entite au milieu de son propre update.
            onInput(new[] { button });
            __instance.RemoveSelf();
            return false;
          }
        }

        // Personne n'a rien presse : on reste en attente, exactement comme l'original.
        return false;
      }
      catch (Exception e)
      {
        Log.Error("MyGamepadListener.Update_prefix: " + e.Message);
        return true;
      }
    }
  }
}
