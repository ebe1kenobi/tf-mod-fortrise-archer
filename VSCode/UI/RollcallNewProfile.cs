using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Creer un profil SANS quitter l'ecran de selection des archers.
  ///
  /// **Pourquoi ici.** Un joueur qui arrive au dernier moment doit sortir du versus,
  /// remonter au menu principal, entrer dans ARCHER, creer sa fiche, revenir - pendant
  /// que trois personnes attendent. Cette fenetre fait le strict necessaire sur place :
  /// un nom, un archer, un costume. Tout le reste - sons, images, couleurs, touches -
  /// se regle plus tard dans la fiche complete, quand on a le temps.
  ///
  /// **Le geste est celui de l'ancien mod CustomName** : HAUT puis Y. Y seul fait
  /// defiler les profils existants, et c'est ce qu'on veut quatre-vingt-dix pour cent
  /// du temps ; il faut donc un second geste pour creer, pas un remplacement du
  /// premier.
  ///
  /// **Elle CREE ou MODIFIE, selon ce que le joueur a deja.** Elle creait toujours, et
  /// c'etait a rebours de l'attente : sur une fiche deja choisie, HAUT+Y voulait dire
  /// "celle-ci, je veux la retoucher" - or on se retrouvait avec une fenetre vide et
  /// l'obligation d'inventer un second nom. La fenetre lit donc le profil attribue au
  /// joueur : s'il y en a un, elle s'ouvre dessus, remplie ; sinon elle en cree un.
  ///
  /// **Les commandes sont celles de la fiche de profil** : haut/bas pour changer de
  /// ligne, gauche/droite pour changer une valeur, Confirmer pour ouvrir le clavier ou
  /// valider, Retour pour renoncer. On ne demande a personne d'apprendre un second jeu
  /// de touches.
  /// </summary>
  public class RollcallNewProfile : MenuItem
  {
    private const float RowStep = 14f;

    // Elargie pour les rubriques du mod Power : "NEEDS POWER MOD" en face de
    // "POWER LB" ne tenait pas dans deux cents pixels.
    private const float PanelWidth = 240f;

    private readonly int playerIndex;
    private readonly Vector2 center;

    /// <summary>La fiche qu'on retouche, ou null quand on en cree une.</summary>
    private readonly ProfileData editing;

    /// <summary>
    /// La case du rollcall qui nous a ouverts.
    ///
    /// Gardee pour lui rendre l'archer choisi ici. Sans elle, changer l'ARCHER d'une
    /// fiche depuis cette fenetre l'ecrivait dans le fichier et laissait le portrait
    /// derriere sur l'ancien personnage : le rattachement ne repasse par le cycle de Y
    /// que si l'on refait tout le tour.
    /// </summary>
    private readonly RollcallElement element;

    private string name = "";
    private int archer;
    private bool alt;
    private int row;

    /// <summary>
    /// Le clavier ouvert, ou null. C'est LUI qu'on guette, pas un drapeau.
    ///
    /// **Un drapeau ne suffisait pas, et c'est ce qui laissait les touches passer.** La
    /// fenetre levait un booleen puis cherchait le clavier dans la couche -1 du menu
    /// pour savoir s'il etait encore la ; il n'y est pas - <c>Scene.Add</c> ne range pas
    /// une entite ordinaire ou <c>MainMenu.Add</c> range ses lignes de menu. La
    /// recherche echouait donc des la premiere image, le drapeau retombait, et la
    /// fenetre se remettait a lire les fleches PENDANT qu'on tapait un nom : chaque
    /// lettre changeait l'archer derriere le clavier.
    ///
    /// Garder l'objet supprime la question : il est vivant tant que sa scene l'est.
    /// </summary>
    private VirtualKeyboard keyboard;

    /// <summary>Vrai tant que le clavier est pose : on lui laisse toutes les touches.</summary>
    private bool Typing => keyboard != null && keyboard.Scene != null;

    private MainMenu menu;
    private bool restoreCanAct;

    /// <summary>
    /// Vrai tant qu'une de ces fenetres est posee, clavier compris.
    ///
    /// Lue par le patch du rollcall pour se taire. <c>MainMenu.CanAct</c> ne suffit
    /// pas : il ne gouverne que les LIGNES de menu, et les portraits du rollcall lisent
    /// les manettes directement sans jamais le consulter - c'est pour cela que taper un
    /// nom au clavier changeait les archers derriere la fenetre.
    /// </summary>
    public static bool IsOpen { get; private set; }

    /// <summary>Les lignes, dans l'ordre d'affichage.</summary>
    private enum Row { Name, Archer, Costume, PowerLB, PowerRB, Aura, Create, Count }

    /// <summary>Les deux emplacements de pouvoir et l'habillage, quand Power est la.</summary>
    private string power = "";
    private string power2 = "";
    private string aura = "";

    public RollcallNewProfile(int playerIndex, Vector2 center, ProfileData editing = null,
        RollcallElement element = null) : base(center)
    {
      this.playerIndex = playerIndex;
      this.center = center;
      this.editing = editing;
      this.element = element;

      if (editing != null)
      {
        // On repart de la fiche telle qu'elle est : la retoucher, c'est partir de ce
        // qu'elle contient, pas d'une page blanche.
        name = editing.Name ?? "";
        archer = Math.Max(0, ArcherCatalog.IndexOf(editing));
        alt = editing.Costume == ProfileCostumes.Alt;
        power = editing.Power ?? "";
        power2 = editing.Power2 ?? "";
        aura = editing.Aura ?? "";
        return;
      }

      // On part de l'archer que ce joueur a deja sous les yeux : le plus souvent
      // c'est celui qu'il veut, et il n'a plus qu'a nommer sa fiche.
      archer = Math.Max(0, TFGame.Characters[playerIndex]);
      alt = TFGame.AltSelect[playerIndex] == ArcherData.ArcherTypes.Alt;
    }

    /// <summary>
    /// MenuItem impose ces cinq membres, et aucun n'a de sens ici : la fenetre n'est
    /// pas une LIGNE de menu qu'on survole, c'est un panneau qui prend les touches
    /// pendant qu'il est la. On herite de MenuItem pour etre acceptee par MainMenu -
    /// c'est ce que fait deja le clavier virtuel - et on laisse ces cinq vides.
    /// </summary>
    protected override void OnConfirm() { }
    protected override void OnSelect() { }
    protected override void OnDeselect() { }
    public override void TweenIn() { }
    public override void TweenOut() { }

    public override void Added()
    {
      base.Added();
      IsOpen = true;

      menu = Scene as MainMenu;

      if (menu != null)
      {
        // Le rollcall continuerait de lire les memes touches derriere la fenetre :
        // sans ce verrou, choisir un archer ici en changerait aussi un a l'ecran.
        restoreCanAct = menu.CanAct;
        menu.CanAct = false;
      }

      Sounds.ui_pause.Play(160f);
    }

    public override void Removed()
    {
      base.Removed();
      IsOpen = false;

      if (menu != null)
      {
        menu.CanAct = restoreCanAct;

        // Une direction encore tenue ne doit pas faire defiler l'ecran retrouve.
        MenuInput.Clear();
      }
    }

    public override void Update()
    {
      base.Update();

      if (Typing)
      {
        return;
      }

      if (keyboard != null)
      {
        // Il vient de se refermer - valide ou abandonne, peu importe. La touche qui
        // l'a ferme est peut-etre encore tenue : sans cet oubli, elle rebondirait
        // aussitot sur la ligne de la fenetre.
        keyboard = null;
        MenuInput.Clear();
        return;
      }

      if (MenuInput.Back)
      {
        Sounds.ui_clickBack.Play(160f);
        RemoveSelf();
        return;
      }

      if (MenuInput.Down)
      {
        row = (row + 1) % (int)Row.Count;
        Sounds.ui_move1.Play(160f);
      }
      else if (MenuInput.Up)
      {
        row = (row + (int)Row.Count - 1) % (int)Row.Count;
        Sounds.ui_move1.Play(160f);
      }

      int step = MenuInput.Right ? 1 : (MenuInput.Left ? -1 : 0);

      if (step != 0)
      {
        Adjust(step);
      }

      if (MenuInput.Confirm)
      {
        Confirm();
      }
    }

    private void Adjust(int step)
    {
      switch ((Row)row)
      {
        case Row.Archer:
          if (ArcherCatalog.Count > 0)
          {
            archer = (archer + step + ArcherCatalog.Count) % ArcherCatalog.Count;

            // Un archer sans costume alternatif remet la ligne a NORMAL toute seule :
            // laisser ALT affiche sur un archer qui n'en a pas serait un mensonge.
            if (!ArcherCatalog.HasAlt(archer))
            {
              alt = false;
            }

            Sounds.ui_move1.Play(160f);
          }
          break;

        case Row.Costume:
          if (ArcherCatalog.HasAlt(archer))
          {
            alt = !alt;
            Sounds.ui_move1.Play(160f);
          }
          else
          {
            Sounds.ui_invalid.Play(160f);
          }
          break;

        case Row.PowerLB:
          power = CyclePower(power, step);
          break;

        case Row.PowerRB:
          power2 = CyclePower(power2, step);
          break;

        case Row.Aura:
          CycleAura(step);
          break;
      }
    }

    /// <summary>
    /// Fait defiler les pouvoirs, avec "aucun choix" en tete du cycle.
    ///
    /// Meme regle que la fiche complete : la chaine vide veut dire DEFAULT - c'est
    /// alors le pouvoir par defaut du mod Power qui s'applique - et ce n'est pas la
    /// meme chose que "aucun pouvoir". Un identifiant inconnu, parce que le pouvoir a
    /// disparu depuis, retombe sur DEFAULT plutot que de bloquer le cycle.
    /// </summary>
    private string CyclePower(string current, int step)
    {
      string[] ids = PowerImport.PowerIds();

      if (ids.Length == 0)
      {
        Sounds.ui_invalid.Play(160f);
        return current;
      }

      int position = 0;

      for (int i = 0; i < ids.Length; i++)
      {
        if (string.Equals(ids[i], current, StringComparison.OrdinalIgnoreCase))
        {
          position = i + 1;
          break;
        }
      }

      int count = ids.Length + 1;
      position = (position + step % count + count) % count;

      Sounds.ui_move1.Play(160f);
      return position == 0 ? "" : ids[position - 1];
    }

    /// <summary>
    /// Fait defiler les habillages.
    ///
    /// Pas de neutre ajoute ici, contrairement aux pouvoirs : le mod Power met deja
    /// "suivre le pouvoir" en tete de sa propre liste.
    /// </summary>
    private void CycleAura(int step)
    {
      string[] ids = PowerImport.AuraIds();

      if (ids.Length == 0)
      {
        Sounds.ui_invalid.Play(160f);
        return;
      }

      int position = 0;

      for (int i = 0; i < ids.Length; i++)
      {
        if (string.Equals(ids[i], aura, StringComparison.OrdinalIgnoreCase))
        {
          position = i;
          break;
        }
      }

      position = (position + step % ids.Length + ids.Length) % ids.Length;

      // Le neutre s'enregistre comme la chaine vide : un profil ecrit avant que cette
      // rubrique existe et un profil remis sur "suivre le pouvoir" doivent donner le
      // meme fichier.
      aura = position == 0 ? "" : ids[position];

      Sounds.ui_move1.Play(160f);
    }

    private void Confirm()
    {
      switch ((Row)row)
      {
        case Row.Name:
          AskName();
          break;

        case Row.Create:
          Create();
          break;

        default:
          // Sur une ligne a fleches, Confirmer descend : c'est ce que fait la fiche.
          row = (row + 1) % (int)Row.Count;
          Sounds.ui_move1.Play(160f);
          break;
      }
    }

    private void AskName()
    {
      // Le clavier virtuel du mod, celui de la fiche : meme apparence, memes touches,
      // et la frappe physique y marche aussi.
      keyboard = new VirtualKeyboard(
          editing != null ? "RENAME PROFILE" : "PROFILE NAME",
          name,
          candidate => Reject(candidate),
          candidate => name = candidate);

      Scene.Add(keyboard);
    }

    /// <summary>Le message d'erreur, ou null si le nom convient.</summary>
    private string Reject(string candidate)
    {
      if (string.IsNullOrWhiteSpace(candidate))
      {
        return "EMPTY NAME";
      }

      foreach (ProfileData existing in ProfileStorage.Profiles)
      {
        // La fiche qu'on retouche ne se fait pas concurrence a elle-meme : sans cette
        // exception, garder son propre nom serait refuse.
        if (existing == editing)
        {
          continue;
        }

        if (string.Equals(existing.Name, candidate.Trim(), StringComparison.OrdinalIgnoreCase))
        {
          return "ALREADY EXISTS";
        }
      }

      return null;
    }

    private void Create()
    {
      if (Reject(name) != null)
      {
        Sounds.ui_invalid.Play(160f);
        row = (int)Row.Name;
        return;
      }

      try
      {
        ProfileData profile = editing ?? ProfileStorage.Add(name.Trim());

        profile.Name = name.Trim();
        ArcherCatalog.SetArcher(profile, archer);
        profile.Costume = alt ? ProfileCostumes.Alt : ProfileCostumes.Normal;

        // Les rubriques du mod Power ne sont ecrites que s'il est la : sans lui, la
        // fenetre les a affichees en grise et n'a rien pu faire defiler - les recopier
        // effacerait ce qu'une fiche contient deja, sur une machine ou le mod aurait
        // simplement ete retire pour la soiree.
        if (PowerImport.Available)
        {
          profile.Power = power;
          profile.Power2 = power2;
        }

        if (PowerImport.AuraAvailable)
        {
          profile.Aura = aura;
        }

        ProfileStorage.Save();

        // Le profil est ATTRIBUE dans la foulee a celui qui vient de le creer : c'est
        // la raison pour laquelle il l'a cree, et lui faire ensuite chercher son nom
        // dans le cycle serait absurde. En retouche, il l'a deja - le reappliquer
        // remet simplement l'archer et les touches a jour.
        ProfileAssignment.Set(playerIndex, profile);
        ProfileControls.Apply(playerIndex);

        // Et l'ECRAN suit. Ecrire la fiche ne suffit pas : le portrait derriere est un
        // objet du rollcall, qui ne relit le profil qu'au passage du cycle de Y.
        MyRollcallElement.ApplyProfile(element, playerIndex, profile);

        Sounds.ui_click.Play(160f);
        Log.Info($"[Rollcall] profil '{profile.Name}' "
            + (editing != null ? "modifie" : "cree") + " depuis l'ecran de selection");
      }
      catch (Exception e)
      {
        Log.Error($"[Rollcall] enregistrement impossible : {e}");
        Sounds.ui_invalid.Play(160f);
      }

      RemoveSelf();
    }

    public override void Render()
    {
      base.Render();

      float height = (int)Row.Count * RowStep + 34f;
      var topLeft = new Vector2(center.X - PanelWidth / 2f, center.Y - height / 2f);

      Draw.Rect(topLeft.X, topLeft.Y, PanelWidth, height, Color.Black * 0.85f);
      Draw.Rect(topLeft.X, topLeft.Y, PanelWidth, 1f, Color.White * 0.4f);
      Draw.Rect(topLeft.X, topLeft.Y + height - 1f, PanelWidth, 1f, Color.White * 0.4f);

      Draw.OutlineTextCentered(TFGame.Font, editing != null ? "EDIT PROFILE" : "NEW PROFILE",
          new Vector2(center.X, topLeft.Y + 10f), Color.White, 1f);

      float y = topLeft.Y + 26f;

      DrawRow(Row.Name, "NAME", string.IsNullOrEmpty(name) ? "-" : name.ToUpperInvariant(), ref y);
      DrawRow(Row.Archer, "ARCHER", ArcherCatalog.NameOf(archer), ref y);
      DrawRow(Row.Costume, "COSTUME",
          ArcherCatalog.HasAlt(archer) ? (alt ? "ALT" : "NORMAL") : "-", ref y);
      // Les rubriques du mod Power. Grisees quand il n'est pas la, comme sur la fiche
      // complete : les cacher ferait croire qu'elles n'existent pas, alors qu'il suffit
      // d'installer un mod pour les avoir.
      bool hasPower = PowerImport.Available;
      bool hasAura = PowerImport.AuraAvailable;

      DrawRow(Row.PowerLB, "POWER LB",
          hasPower ? PowerLabel(power) : NeedsPower, ref y, hasPower);
      DrawRow(Row.PowerRB, "POWER RB",
          hasPower ? PowerLabel(power2) : NeedsPower, ref y, hasPower);
      DrawRow(Row.Aura, "AURA",
          hasAura ? AuraLabel(aura) : NeedsPower, ref y, hasAura);

      DrawRow(Row.Create, editing != null ? "SAVE" : "CREATE", "", ref y);

      Draw.TextCentered(TFGame.Font, "BACK: CANCEL",
          new Vector2(center.X, topLeft.Y + height + 8f), Color.Gray);
    }

    /// <summary>Ce qu'on affiche a droite d'une rubrique que le mod Power remplirait.</summary>
    private const string NeedsPower = "NEEDS POWER MOD";

    /// <summary>
    /// Libelle du pouvoir choisi. "DEFAULT" quand le profil n'en impose aucun : c'est
    /// alors le pouvoir par defaut du mod Power qui s'applique, et ce n'est pas la meme
    /// chose que "aucun pouvoir".
    /// </summary>
    private static string PowerLabel(string powerId)
    {
      return string.IsNullOrEmpty(powerId)
          ? "DEFAULT"
          : PowerImport.TitleOf(powerId).ToUpperInvariant();
    }

    /// <summary>
    /// Libelle de l'habillage, ou "NONE" quand rien n'est choisi.
    ///
    /// Il affichait "FROM POWER", ce qui etait vrai tant qu'un pouvoir declarait son
    /// propre halo. Ils n'en declarent plus - seul ce reglage donne une aura - donc
    /// une fiche qui ne choisit rien ne brule pas.
    /// </summary>
    private static string AuraLabel(string auraId)
    {
      return string.IsNullOrEmpty(auraId)
          ? "NONE"
          : PowerImport.AuraTitleOf(auraId).ToUpperInvariant();
    }

    private void DrawRow(Row which, string label, string value, ref float y,
        bool enabled = true)
    {
      bool here = (Row)row == which;

      Color color = here ? Calc.HexToColor("FFEC5E") : Color.White;

      // Grisee : la ligne se survole encore - on doit pouvoir la lire et passer
      // dessus - mais elle annonce qu'elle ne fera rien.
      if (!enabled)
      {
        color = here ? Color.Gray : Color.Gray * 0.6f;
      }

      float left = center.X - PanelWidth / 2f + 12f;

      Draw.Text(TFGame.Font, here ? ">" : " ", new Vector2(left - 8f, y), color);
      Draw.Text(TFGame.Font, label, new Vector2(left, y), color);

      if (!string.IsNullOrEmpty(value))
      {
        Draw.Text(TFGame.Font, value,
            new Vector2(center.X + PanelWidth / 2f - 12f - TFGame.Font.MeasureString(value).X, y),
            color);
      }

      y += RowStep;
    }
  }
}
