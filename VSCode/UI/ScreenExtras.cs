using System.Collections.Generic;
using Monocle;
using TowerFall;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Ce qu'un ecran ajoute au menu SANS que ce soit un item : bandeaux de titre,
  /// messages d'absence, notes.
  ///
  /// MainMenu balaie tout seul les MenuItem en changeant d'etat - c'est lui qui les a
  /// poses - mais pas les entites ordinaires. Chaque ecran qui en ajoutait une la
  /// laissait donc derriere lui, affichee par-dessus tous les ecrans suivants, jusqu'a
  /// la fermeture du jeu. Le message "drop wav or ogg files in..." restait ainsi visible
  /// une fois la musique choisie, et il n'etait pas le seul : le defaut touchait les
  /// neuf messages du mod.
  ///
  /// Plutot que de se souvenir, ecran par ecran, de retirer ce qu'on a ajoute - ce
  /// qu'aucun des quinze n'avait fait - on passe par ici et le nettoyage est commun.
  /// Un ecran a la fois est actif, donc une seule liste suffit.
  /// </summary>
  public static class ScreenExtras
  {
    private static readonly List<Entity> added = new List<Entity>();

    /// <summary>Pose une entite decorative et la retient pour le nettoyage.</summary>
    public static T Add<T>(MainMenu main, T entity) where T : Entity
    {
      if (main == null || entity == null)
      {
        return entity;
      }

      main.Add(entity);
      added.Add(entity);
      return entity;
    }

    /// <summary>
    /// Retire tout ce que l'ecran qu'on quitte avait pose. Appelee depuis son
    /// <c>Destroy</c>, et sans risque si la liste est vide.
    /// </summary>
    public static void Clear()
    {
      foreach (Entity entity in added)
      {
        entity?.RemoveSelf();
      }

      added.Clear();
    }
  }
}
