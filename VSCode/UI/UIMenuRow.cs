using System;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Ligne de menu : un libelle a gauche, une valeur facultative alignee sur le bord
  /// droit, et selon les cas une validation, un cyclage gauche/droite et un
  /// raccourci sur le bouton Alt.
  ///
  /// OptionsButton, le bouton de l'ecran d'options du jeu, ne convient pas ici : il
  /// centre sa valeur a trente pixels de son ancrage, ce qui va pour "ON" ou "OFF"
  /// mais fait chevaucher le libelle des qu'on affiche un nom d'archer. Il n'expose
  /// pas non plus de raccourci sur le bouton Alt, dont on a besoin pour supprimer.
  /// </summary>
  public class UIMenuRow : MenuItem
  {
    /// <summary>
    /// Largeur utile de la ligne : la valeur est calee sur son bord droit. Nommee
    /// ainsi et non Width, qui designe deja chez Entity la boite de collision.
    /// </summary>
    public float ContentWidth = 190f;

    /// <summary>Valeur affichee a droite. Relue a chaque image, elle suit les changements.</summary>
    public Func<string> RightText;

    public Action OnConfirmed;
    public Action OnLeft;
    public Action OnRight;

    /// <summary>Action du bouton Alt, annoncee au joueur par <see cref="AltGuide"/>.</summary>
    public Action OnAlt;
    public string AltGuide;

    /// <summary>Appele quand la ligne prend le focus.</summary>
    public Action OnSelected;

    /// <summary>
    /// Une ligne PRESENTE mais qu'on ne peut pas changer, parce qu'il manque quelque
    /// chose - le mod qui la remplit, une IA installee.
    ///
    /// Elle est affichee grisee plutot que cachee : une rubrique absente ne dit rien,
    /// alors qu'une rubrique grisee dit qu'elle existe et qu'il manque une piece. On
    /// apprend ainsi qu'un mod complementaire existe sans avoir a lire le README.
    /// </summary>
    public Func<bool> IsInactive;

    /// <summary>Ce qui manque, affiche a droite quand la ligne est inactive.</summary>
    public Func<string> InactiveText;

    private bool Inactive => IsInactive != null && IsInactive();

    /// <summary>
    /// Dessine par-dessus la ligne, une fois son texte pose. Sert aux lignes qui ont
    /// besoin de montrer autre chose qu'un libelle - une pastille de couleur, par
    /// exemple, qu'aucun code hexadecimal ne remplace a l'oeil.
    /// </summary>
    public Action OnRendered;

    private readonly string label;
    private readonly Vector2 tweenFrom;
    private readonly Vector2 tweenTo;
    private readonly Wiggler selectedWiggler;
    private readonly Wiggler changedWiggler;

    public UIMenuRow(Vector2 position, Vector2 tweenFrom, string label) : base(position)
    {
      this.label = label;
      this.tweenFrom = tweenFrom;
      tweenTo = position;

      selectedWiggler = Wiggler.Create(20, 4f, null, null, false, false);
      Add(selectedWiggler);
      changedWiggler = Wiggler.Create(30, 5f, null, null, false, false);
      Add(changedWiggler);
    }

    public override void Update()
    {
      // Un panneau modal - roue chromatique, clavier virtuel - baisse CanAct le temps
      // qu'il est ouvert. Sans ce test, les fleches piloteraient a la fois le panneau
      // et la ligne restee selectionnee dessous. C'est la convention que suivent les
      // widgets de FortRise, UIColorInputFieldButton en tete.
      if (MainMenu != null && !MainMenu.CanAct)
      {
        return;
      }

      base.Update();

      if (!Selected)
      {
        return;
      }

      // Inactive : la ligne se selectionne encore - c'est ce qui permet de LIRE ce
      // qui manque - mais aucune de ses actions ne part. Base.Update a deja tourne,
      // donc le curseur continue de la traverser normalement.
      if (Inactive)
      {
        return;
      }

      if (OnAlt != null && MenuInput.Alt)
      {
        OnAlt();
        return;
      }

      // MenuInput.Left et Right portent deja la repetition au maintien : inutile
      // d'en tenir une ici.
      if (OnRight != null && MenuInput.Right)
      {
        OnRight();
        changedWiggler.Start();
        Sounds.ui_move1.Play(160f, 1f);
        return;
      }

      if (OnLeft != null && MenuInput.Left)
      {
        OnLeft();
        changedWiggler.Start();
        Sounds.ui_move1.Play(160f, 1f);
      }
    }

    public override void Render()
    {
      base.Render();

      bool inactive = Inactive;

      Color color = Selected ? OptionsButton.SelectedColor : OptionsButton.NotSelectedColor;

      // Grise, meme selectionnee : c'est le seul signe qui distingue une ligne qu'on
      // ne peut pas changer d'une ligne dont on n'a simplement pas trouve la touche.
      if (inactive)
      {
        color = Color.Lerp(color, Color.Gray, 0.75f);
      }

      var offset = new Vector2(5f * selectedWiggler.Value, 0f);

      // Les libelles passent par le filtre : un caractere inconnu de la police ferait
      // lever MeasureString en plein rendu, et le jeu tomberait.
      Draw.OutlineTextJustify(TFGame.Font, MenuText.Safe(label), Position + offset, color, Color.Black,
          new Vector2(0f, 0.5f), 1f);

      OnRendered?.Invoke();

      // Inactive, la valeur cede la place a ce qui manque : afficher DEFAULT a cote
      // d'une rubrique qu'on ne peut pas changer laisserait croire a un reglage.
      string right = MenuText.Safe(inactive ? InactiveText?.Invoke() : RightText?.Invoke());
      if (string.IsNullOrEmpty(right))
      {
        return;
      }

      // Les chevrons ne sont montres que sur la ligne selectionnee : ils indiquent
      // que la valeur se change sur place, sans encombrer les autres lignes.
      if (Selected && !inactive && (OnLeft != null || OnRight != null))
      {
        right = "< " + right + " >";
      }

      Draw.OutlineTextJustify(TFGame.Font, right,
          Position + new Vector2(ContentWidth + 2f * changedWiggler.Value, 0f) + offset,
          color * (Selected ? 1f : 0.65f), Color.Black, new Vector2(1f, 0.5f), 1f);
    }

    public override void TweenIn()
    {
      Position = tweenFrom;
      Tween tween = Tween.Create(Tween.TweenMode.Oneshot, Ease.CubeOut, 20, true);
      tween.OnUpdate = t => Position = Vector2.Lerp(tweenFrom, tweenTo, t.Eased);
      Add(tween);
    }

    public override void TweenOut()
    {
      Vector2 start = Position;
      Tween tween = Tween.Create(Tween.TweenMode.Oneshot, Ease.CubeIn, 12, true);
      tween.OnUpdate = t => Position = Vector2.Lerp(start, tweenFrom, t.Eased);
      Add(tween);
    }

    protected override void OnSelect()
    {
      selectedWiggler.Start();

      if (MainMenu != null)
      {
        // La liste peut depasser l'ecran : on suit la ligne courante plutot que de
        // laisser le joueur descendre dans le vide. TweenUICameraToY borne de
        // lui-meme la cible a MaxUICameraY.
        MainMenu.TweenUICameraToY(Math.Max(0f, Y - 120f), 10);

        if (AltGuide != null)
        {
          MainMenu.ButtonGuideC.SetDetails(MenuButtonGuide.ButtonModes.Alt, AltGuide);
        }
        else
        {
          MainMenu.ButtonGuideC.Clear();
        }
      }

      OnSelected?.Invoke();
    }

    protected override void OnDeselect()
    {
    }

    protected override void OnConfirm()
    {
      if (OnConfirmed == null)
      {
        return;
      }

      changedWiggler.Start();
      Sounds.ui_click.Play(160f, 1f);
      OnConfirmed();
    }
  }
}
