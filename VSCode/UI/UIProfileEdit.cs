using System;
using System.Collections.Generic;
using FortRise;
using Microsoft.Xna.Framework;
using Monocle;
using TowerFall;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Fiche d'un profil : nom, archer prefere, costume, suppression.
  ///
  /// Le profil edite arrive par <see cref="UIProfilesMenu.Editing"/>. Il est deja
  /// present dans le stockage quand cet ecran s'ouvre, y compris a la creation : les
  /// modifications portent donc directement sur l'objet, et l'ecriture sur disque a
  /// lieu en sortie d'ecran plutot qu'a chaque touche.
  /// </summary>
  public class UIProfileEdit : CustomMenuState
  {
    // La fiche a grossi au fil des rubriques : dix lignes tiennent tout juste dans les
    // 240 pixels de haut, en laissant la place au guide des boutons en bas d'ecran.
    private const float FirstRowY = 46f;
    private const float RowStep = 16f;
    private const float RowX = 120f;
    private static readonly Vector2 PreviewPosition = new Vector2(56f, 108f);

    private ProfileData profile;
    private UIProfilePreview preview;
    private bool saved;

    public UIProfileEdit(MainMenu main) : base(main)
    {
    }

    public override void Create()
    {
      MainMenu.MenuState listState = ModRegisters.MenuState<UIProfilesMenu>();

      profile = UIProfilesMenu.Editing;
      if (profile == null)
      {
        // Peut arriver si l'ecran est atteint autrement que par la liste. Rien a
        // editer : on repart d'ou on aurait du venir.
        MenuNav.Switch(Main, listState);
        return;
      }

      saved = false;
      ScreenTitles.Apply(Main, ModRegisters.MenuState<UIProfileEdit>());

      Main.BackState = MenuNav.Arrive(Main, listState);
      Main.TweenBGCameraToY(2);

      preview = new UIProfilePreview(PreviewPosition);
      preview.Show(profile);
      Main.Add(preview);

      var rows = new List<UIMenuRow>();

      UIMenuRow nameRow = MakeRow(rows.Count, "NAME");
      nameRow.RightText = () => DisplayName(profile);
      nameRow.OnConfirmed = AskRename;
      rows.Add(nameRow);

      UIMenuRow archerRow = MakeRow(rows.Count, "ARCHER");
      archerRow.RightText = () => ArcherCatalog.NameOf(ArcherCatalog.IndexOf(profile));
      archerRow.OnLeft = () => CycleArcher(-1);
      archerRow.OnRight = () => CycleArcher(1);
      rows.Add(archerRow);

      // Qui pilote ce profil. Juste sous l'archer parce que c'est du meme ordre :
      // l'identite de l'archer, avant tout ce qui l'habille.
      //
      // Toujours posee, meme sans mod d'IA : elle est alors grisee sur HUMAN. C'est le
      // seul moyen d'apprendre qu'une IA peut prendre ce profil - avec ses pouvoirs,
      // ses sons et ses couleurs, puisque tout cela vit dans le profil et non dans le
      // pilote.
      UIMenuRow aiRow = MakeRow(rows.Count, "CONTROL");
      aiRow.RightText = () => AiLabel(profile.Ai);
      aiRow.OnLeft = () => CycleAi(-1);
      aiRow.OnRight = () => CycleAi(1);
      aiRow.OnConfirmed = () => CycleAi(1);
      aiRow.IsInactive = () => !AiImport.Available;
      aiRow.InactiveText = () => "HUMAN (NO AI MOD)";
      rows.Add(aiRow);

      UIMenuRow costumeRow = MakeRow(rows.Count, "COSTUME");
      costumeRow.RightText = CostumeLabel;
      costumeRow.OnLeft = ToggleCostume;
      costumeRow.OnRight = ToggleCostume;
      costumeRow.OnConfirmed = ToggleCostume;
      rows.Add(costumeRow);

      // L'arme qui remplace l'arc. Juste apres le costume et avant les pouvoirs : c'est
      // ce que l'archer tient en main, donc encore de l'ordre de son apparence. Toujours
      // posee, grisee sans le mod Weapons - meme raison que les pouvoirs ci-dessous.
      UIMenuRow weaponRow = MakeRow(rows.Count, "WEAPON");
      weaponRow.RightText = () => WeaponLabel(profile.Weapon);
      weaponRow.OnLeft = () => CycleWeapon(-1);
      weaponRow.OnRight = () => CycleWeapon(1);
      weaponRow.OnConfirmed = () => CycleWeapon(1);
      weaponRow.IsInactive = () => !WeaponImport.Available;
      weaponRow.InactiveText = () => "NEEDS WEAPONS MOD";
      rows.Add(weaponRow);

      // Les rubriques de pouvoir sont TOUJOURS posees, meme sans le mod Power - elles
      // sont alors grisees et disent ce qui manque. Les cacher etait plus propre a
      // l'ecran, mais personne ne pouvait deviner qu'un mod complementaire existait :
      // une rubrique absente ne dit rien, une rubrique grisee dit qu'il manque une
      // piece.
      //
      // Deux rubriques, une par gachette du haut : le mod Power donne un emplacement a
      // chacune. Les libelles nomment la touche plutot que le rang - "POWER 2" ne
      // dirait pas ou appuyer.
      UIMenuRow powerRow = MakeRow(rows.Count, "POWER LB");
      powerRow.RightText = () => PowerLabel(profile.Power);
      powerRow.OnLeft = () => CyclePower(-1, false);
      powerRow.OnRight = () => CyclePower(1, false);
      powerRow.OnConfirmed = () => CyclePower(1, false);
      powerRow.IsInactive = () => !PowerImport.Available;
      powerRow.InactiveText = () => NeedsPower;
      rows.Add(powerRow);

      UIMenuRow power2Row = MakeRow(rows.Count, "POWER RB");
      power2Row.RightText = () => PowerLabel(profile.Power2);
      power2Row.OnLeft = () => CyclePower(-1, true);
      power2Row.OnRight = () => CyclePower(1, true);
      power2Row.OnConfirmed = () => CyclePower(1, true);
      power2Row.IsInactive = () => !PowerImport.Available;
      power2Row.InactiveText = () => NeedsPower;
      rows.Add(power2Row);

      // La musique de victoire, et non un son de plus : elle remplace la piste de fin
      // de manche au lieu de se jouer par-dessus, elle n'a donc rien a faire dans
      // l'ecran des sons - ou elle aurait pourtant sa case WIN juste a cote.
      UIMenuRow musicRow = MakeRow(rows.Count, "VICTORY MUSIC");
      musicRow.RightText = () => ProfileMusic.Label(profile);
      musicRow.OnLeft = () => CycleMusic(-1);
      musicRow.OnRight = () => CycleMusic(1);
      // Valider ouvre la liste des fichiers ; les fleches font defiler les pistes du
      // jeu. Les treize pistes se connaissent par coeur et se prennent au vol, alors
      // qu'un fichier apporte se cherche dans une liste - il y en a autant qu'on en
      // depose.
      musicRow.OnConfirmed = PickMusicFile;
      rows.Add(musicRow);

      // Les fatalities du mod Arcade que ce joueur execute. Toujours posee, grisee sans
      // Arcade - meme raison que les pouvoirs.
      UIMenuRow fatalityRow = MakeRow(rows.Count, "FATALITY");
      fatalityRow.RightText = () => UIProfileFatalities.Label(profile);
      fatalityRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileFatalities>());
      fatalityRow.IsInactive = () => !ArcadeImport.Available;
      fatalityRow.InactiveText = () => "NEEDS ARCADE MOD";
      rows.Add(fatalityRow);

      UIMenuRow soundsRow = MakeRow(rows.Count, "SOUNDS");
      soundsRow.RightText = TotalSounds;
      soundsRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileSounds>());
      rows.Add(soundsRow);

      UIMenuRow imagesRow = MakeRow(rows.Count, "IMAGES");
      imagesRow.RightText = CountImages;
      imagesRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileImages>());
      rows.Add(imagesRow);

      UIMenuRow colorsRow = MakeRow(rows.Count, "COLORS");
      colorsRow.RightText = CountTrials;
      colorsRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileTrials>());
      rows.Add(colorsRow);

      // La couleur qui ANNONCE le profil : le nom au debut de la manche, l'empennage des
      // fleches, la brume et le nuage d'esquive. Elle etait jusqu'ici deduite du sprite,
      // et la deduction se trompe : elle prend la teinte la plus etendue du corps, donc
      // le vetement plutot que ce qui distingue le personnage a l'oeil.
      //
      // Juste sous COLORS, parce qu'elle en depend : les fleches proposees sont celles
      // que le personnage porte reellement, telles que les essais les ont laissees.
      UIMenuRow accentRow = MakeRow(rows.Count, "ACCENT");
      accentRow.RightText = () => AccentLabel();
      accentRow.OnLeft = () => CycleAccent(-1);
      accentRow.OnRight = () => CycleAccent(1);
      // Valider ouvre la roue : les fleches font le tour des couleurs du personnage - ce
      // qu'on veut neuf fois sur dix - et la roue sert au dixieme cas, quand la teinte
      // voulue n'est sur aucun pixel.
      accentRow.OnConfirmed = () => PickAccent(accentRow);
      accentRow.OnAlt = () => { profile.Accent = ""; saved = false; };
      accentRow.AltGuide = "AUTO";
      accentRow.OnRendered = () =>
      {
        Color? shown = SpriteRecolor.DominantColor(profile);
        if (shown == null)
        {
          return;
        }

        Vector2 at = accentRow.Position + new Vector2(accentRow.ContentWidth + 8f, -4f);
        Draw.Rect(at.X, at.Y, 9f, 9f, shown.Value);
        Draw.HollowRect(new Rectangle((int)at.X, (int)at.Y, 9, 9), Color.Black);
      };
      rows.Add(accentRow);

      UIMenuRow gamepadRow = MakeRow(rows.Count, "GAMEPAD");
      gamepadRow.RightText = () => profile.Gamepad == null ? "GLOBAL" : "CUSTOM";
      gamepadRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileGamepad>());
      rows.Add(gamepadRow);

      UIMenuRow keyboardRow = MakeRow(rows.Count, "KEYBOARD");
      keyboardRow.RightText = () => profile.Keyboard == null ? "GLOBAL" : "CUSTOM";
      keyboardRow.OnConfirmed = () => MenuNav.Push(Main, ModRegisters.MenuState<UIProfileKeyboard>());
      rows.Add(keyboardRow);

      UIMenuRow saveRow = MakeRow(rows.Count, "SAVE");
      saveRow.RightText = () => saved ? "SAVED" : "";
      saveRow.OnConfirmed = SaveAndClose;
      rows.Add(saveRow);

      UIMenuRow deleteRow = MakeRow(rows.Count, "DELETE PROFILE");
      deleteRow.OnConfirmed = AskDelete;
      rows.Add(deleteRow);

      for (int i = 0; i < rows.Count; i++)
      {
        if (i > 0)
        {
          rows[i].UpItem = rows[i - 1];
        }

        if (i + 1 < rows.Count)
        {
          rows[i].DownItem = rows[i + 1];
        }
      }

      Main.Add(rows);

      // Filet pour les rubriques a venir : si la liste depasse un jour la hauteur
      // disponible, elle defilera au lieu de cacher ses dernieres lignes.
      float lastY = FirstRowY + (rows.Count - 1) * RowStep;
      Main.MaxUICameraY = Math.Max(0f, lastY - 190f);

      // Le curseur retrouve la ligne qu'on avait quittee, et non la premiere :
      // sans cela, chaque aller-retour dans un sous-ecran oblige a redescendre.
      MenuNav.Track(Main, rows);
      Main.ToStartSelected = rows[MenuNav.Resume(Main, rows.Count)];
    }

    public override void Destroy()
    {
      // Filet de securite : quelle que soit la facon de sortir de l'ecran, y compris
      // par le bouton retour sans passer par SAVE, l'etat en memoire part sur le
      // disque. Rien de ce qui a ete change n'est perdu.
      ProfileStorage.Save();

      // Ni profile ni preview ne sont remis a null ici. Destroy() est appele au
      // debut de la transition, mais les lignes de l'ecran sortant continuent d'etre
      // dessinees une douzaine d'images pendant qu'elles glissent hors champ, et
      // leurs libelles relisent le profil a chaque image.
    }

    /// <summary>
    /// Libelle du pouvoir choisi. "DEFAULT" quand le profil n'en impose aucun :
    /// c'est alors le pouvoir par defaut regle dans Aura qui s'applique, et ce
    /// n'est pas la meme chose que "aucun pouvoir".
    /// </summary>
    private string PowerLabel(string powerId)
    {
      return string.IsNullOrEmpty(powerId)
          ? "DEFAULT"
          : PowerImport.TitleOf(powerId).ToUpperInvariant();
    }

    /// <summary>
    /// Libelle de l'arme choisie. "DEFAULT" quand le profil n'en impose aucune : c'est
    /// alors l'arme par defaut reglee dans Weapons - l'arc, tant qu'on n'y a pas touche.
    /// </summary>
    private static string WeaponLabel(string weaponId)
    {
      return string.IsNullOrEmpty(weaponId)
          ? "DEFAULT"
          : WeaponImport.TitleOf(weaponId).ToUpperInvariant();
    }

    /// <summary>Fait defiler les armes, DEFAULT en tete du cycle.</summary>
    private void CycleWeapon(int direction)
    {
      string[] ids = WeaponImport.WeaponIds();
      if (ids.Length == 0)
      {
        return;
      }

      // Position dans le cycle : 0 = DEFAULT, puis les armes. Un identifiant inconnu -
      // arme retiree depuis l'enregistrement - est traite comme DEFAULT.
      int position = 0;
      for (int i = 0; i < ids.Length; i++)
      {
        if (string.Equals(ids[i], profile.Weapon, StringComparison.OrdinalIgnoreCase))
        {
          position = i + 1;
          break;
        }
      }

      int count = ids.Length + 1;
      position = (position + direction % count + count) % count;

      profile.Weapon = position == 0 ? "" : ids[position - 1];
      saved = false;

      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>Ce qu'on affiche a droite d'une rubrique que le mod Power remplirait.</summary>
    private const string NeedsPower = "NEEDS POWER MOD";

    /// <summary>Le pilote, ou HUMAN quand aucun agent n'est choisi.</summary>
    private static string AiLabel(string agent)
    {
      return string.IsNullOrEmpty(agent) ? "HUMAN" : agent.ToUpperInvariant();
    }

    /// <summary>
    /// Fait defiler les pilotes : HUMAN d'abord, puis les agents installes.
    ///
    /// HUMAN est ajoute ici et n'est pas dans la liste rendue par LoaderAI : cette
    /// liste ne contient que des agents, et l'humain n'en est pas un.
    /// </summary>
    private void CycleAi(int direction)
    {
      string[] types = AiImport.Types();
      if (types.Length == 0)
      {
        return;
      }

      // Position dans le cycle : 0 = HUMAN, puis les agents. Un agent inconnu - mod
      // d'IA retire depuis l'enregistrement - est traite comme HUMAN.
      int position = 0;
      for (int i = 0; i < types.Length; i++)
      {
        if (string.Equals(types[i], profile.Ai, StringComparison.OrdinalIgnoreCase))
        {
          position = i + 1;
          break;
        }
      }

      int count = types.Length + 1;
      position = (position + direction % count + count) % count;

      profile.Ai = position == 0 ? "" : types[position - 1];

      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>
    /// Fait defiler les pouvoirs d'un emplacement, avec "aucun choix" comme premiere
    /// entree du cycle. Un profil doit pouvoir revenir au defaut du mod Power sans
    /// qu'on ait a le supprimer.
    /// </summary>
    /// <param name="second">Faux pour l'emplacement LB, vrai pour RB.</param>
    private void CyclePower(int direction, bool second)
    {
      string[] ids = PowerImport.PowerIds();
      if (ids.Length == 0)
      {
        return;
      }

      string current = second ? profile.Power2 : profile.Power;

      // Position dans le cycle : 0 = DEFAULT, puis les pouvoirs. Un identifiant
      // inconnu - pouvoir retire depuis l'enregistrement - est traite comme DEFAULT.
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
      position = (position + direction % count + count) % count;

      string chosen = position == 0 ? "" : ids[position - 1];
      if (second)
      {
        profile.Power2 = chosen;
      }
      else
      {
        profile.Power = chosen;
      }

      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>
    /// Fait defiler la musique de victoire : ARCHER, puis les pistes du jeu, puis les
    /// fichiers deposes dans la banque.
    /// </summary>
    private void CycleMusic(int direction)
    {
      profile.VictoryMusic = ProfileMusic.Next(profile.VictoryMusic, direction);
      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>Ouvre la liste des fichiers de la banque pour ce profil.</summary>
    private void PickMusicFile()
    {
      ProfileData captured = profile;

      MusicEditing.Subject = DisplayName(captured);
      MusicEditing.Get = () => captured.VictoryMusic;
      MusicEditing.Set = value => captured.VictoryMusic = value;

      MenuNav.Push(Main, ModRegisters.MenuState<UIMusicPicker>());
    }

    /// <summary>
    /// Les couleurs proposees : le repli automatique, puis celles que le personnage
    /// porte reellement.
    ///
    /// Corps, tetes, chapeau et arc, dans cet ordre : c'est celui de la surface occupee,
    /// donc de ce qu'on voit en premier. La fleche encochee et le cadavre en sont exclus
    /// - ils ne servent qu'un instant, et leurs teintes sont deja dans les autres.
    /// </summary>
    private static readonly string[] AccentParts =
    {
      SpriteRecolor.Body,
      SpriteRecolor.Head,
      SpriteRecolor.HeadNoHat,
      SpriteRecolor.Hat,
      SpriteRecolor.Bow
    };

    private string AccentLabel()
    {
      if (profile == null || !SpriteRecolor.TryParse(profile.Accent, out Color _))
      {
        // "AUTO" et non le code de la couleur deduite : la difference entre "je subis"
        // et "j'ai choisi" est justement ce que cette ligne sert a montrer. La pastille
        // dessinee a cote donne la couleur dans les deux cas.
        return "AUTO";
      }

      return SpriteRecolor.ToHex(SpriteRecolor.TryParse(profile.Accent, out Color set)
          ? set
          : Color.White);
    }

    /// <summary>
    /// Fait le tour des couleurs du personnage, AUTO compris.
    ///
    /// On repart de la couleur courante retrouvee dans la liste plutot que d'un index
    /// garde de cote : la palette change des qu'on retouche un essai, et un index
    /// survivant a ce changement designerait une autre teinte que celle affichee.
    /// </summary>
    private void CycleAccent(int direction)
    {
      List<Color> palette = SpriteRecolor.FinalPalette(profile, AccentParts);

      // La liste parcourue est AUTO suivi de la palette : d'ou l'index zero reserve.
      int current = 0;

      if (SpriteRecolor.TryParse(profile.Accent, out Color set))
      {
        for (int i = 0; i < palette.Count; i++)
        {
          if (palette[i].PackedValue == set.PackedValue)
          {
            current = i + 1;
            break;
          }
        }

        // Couleur venue de la roue, absente du sprite : elle occupe un cran a elle, juste
        // apres AUTO, sinon un appui a droite la ferait disparaitre sans retour possible.
        if (current == 0)
        {
          palette.Insert(0, set);
          current = 1;
        }
      }

      int total = palette.Count + 1;
      int next = ((current + direction) % total + total) % total;

      profile.Accent = next == 0 ? "" : SpriteRecolor.ToHex(palette[next - 1]);
      saved = false;

      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>Ouvre la roue des couleurs pour une teinte absente du personnage.</summary>
    private void PickAccent(MenuItem back)
    {
      ProfileData captured = profile;

      Main.Add(new UIInputColor(back,
          chosen =>
          {
            captured.Accent = SpriteRecolor.ToHex(chosen);
            saved = false;
          },
          new Vector2(160f, 120f)));
    }

    private UIMenuRow MakeRow(int index, string label)
    {
      float y = FirstRowY + index * RowStep;
      var from = new Vector2(index % 2 == 0 ? -200f : 520f, y);

      return new UIMenuRow(new Vector2(RowX, y), from, label)
      {
        ContentWidth = 175f
      };
    }

    private void AskRename()
    {
      Main.Add(new VirtualKeyboard(
          "PROFILE NAME",
          profile.Name,
          name => UIProfilesMenu.RejectName(name, profile),
          name =>
          {
            // Le dossier de sons porte le nom du profil pour rester lisible : il doit
            // suivre le renommage, sinon les sons deja choisis seraient orphelins.
            string previous = profile.Name;
            profile.Name = name;

            // Sons et images vivent tous deux sous le dossier du profil : deplacer
            // celui-ci emmene les deux, mais le cache d'images garde des chemins de
            // l'ancien nom.
            ProfileSfx.MoveProfileFolder(previous, name);
            ProfileImages.OnProfileRenamed(profile);
          }));
    }

    /// <summary>
    /// Nombre total de sons attaches au profil, tous evenements confondus. Donne une
    /// idee depuis la fiche sans avoir a ouvrir l'ecran des sons.
    /// </summary>
    private string TotalSounds()
    {
      if (profile == null || string.IsNullOrEmpty(profile.Name))
      {
        return "";
      }

      int total = 0;

      foreach (string soundEvent in SoundEvents.Fixed)
      {
        total += ProfileSfx.CountAssigned(profile.Name, soundEvent);
      }

      foreach (ProfileData other in ProfileStorage.Profiles)
      {
        if (!ReferenceEquals(other, profile) && !string.IsNullOrEmpty(other.Name))
        {
          total += ProfileSfx.CountAssigned(profile.Name, SoundEvents.KilledBy(other.Name));
        }
      }

      return total == 0 ? "-" : total.ToString();
    }

    private void CycleArcher(int direction)
    {
      int count = ArcherCatalog.Count;
      if (count == 0)
      {
        return;
      }

      int index = ArcherCatalog.IndexOf(profile) + direction;
      ArcherCatalog.SetArcher(profile, index);

      // Les essais sont ranges par archer et par costume : changer d''archer ne perd
      // plus rien, ceux de l''ancien restent en place et sortent simplement du filtre.
      // Seule la palette relevee dans l''atlas doit etre relue.
      SpriteRecolor.Forget(profile);

      // Un archer sans tenue alternative afficherait "ALT" pour un portrait
      // identique : on retombe sur la tenue normale plutot que d'annoncer un choix
      // qui ne se voit pas.
      if (profile.IsAlt && !ArcherCatalog.HasAlt(ArcherCatalog.IndexOf(profile)))
      {
        profile.Costume = ProfileCostumes.Normal;
      }
    }

    /// <summary>Nombre d''essais pour l''archer et le costume courants.</summary>
    private string CountTrials()
    {
      if (profile == null)
      {
        return "";
      }

      int count = ProfileTrials.For(profile).Count;
      return count == 0 ? "-" : count.ToString();
    }

    /// <summary>Nombre d''emplacements d'image remplis, sur les six possibles.</summary>
    private string CountImages()
    {
      if (profile == null || string.IsNullOrEmpty(profile.Name))
      {
        return "";
      }

      int filled = 0;
      foreach (string slot in ProfileImages.Slots)
      {
        if (ProfileImages.HasImage(profile, slot))
        {
          filled++;
        }
      }

      return filled == 0 ? "-" : filled + "/" + ProfileImages.Slots.Length;
    }

    private static string DisplayName(ProfileData profile)
    {
      return profile == null || string.IsNullOrEmpty(profile.Name) ? "(UNNAMED)" : profile.Name;
    }

    /// <summary>
    /// Ecrit la fiche et revient a la liste.
    ///
    /// La sortie par le bouton retour enregistre aussi : ce bouton ne rend pas la
    /// sauvegarde possible, il la rend visible, et sert de "termine" explicite.
    /// </summary>
    private void SaveAndClose()
    {
      ProfileStorage.Save();
      saved = true;
      MenuNav.Switch(Main, ModRegisters.MenuState<UIProfilesMenu>());
    }

    private string CostumeLabel()
    {
      if (profile == null || !ArcherCatalog.HasAlt(ArcherCatalog.IndexOf(profile)))
      {
        return ProfileCostumes.Normal + " (ONLY)";
      }

      return profile.IsAlt ? ProfileCostumes.Alt : ProfileCostumes.Normal;
    }

    private void ToggleCostume()
    {
      if (!ArcherCatalog.HasAlt(ArcherCatalog.IndexOf(profile)))
      {
        return;
      }

      profile.Costume = profile.IsAlt ? ProfileCostumes.Normal : ProfileCostumes.Alt;
    }

    private void AskDelete()
    {
      ProfileData deleted = profile;
      Dialogs.Confirm(Main, "DELETE PROFILE", DisplayName(deleted),
          () =>
          {
            ProfileStorage.Remove(deleted);
            UIProfilesMenu.Editing = null;
            MenuNav.Switch(Main, ModRegisters.MenuState<UIProfilesMenu>());
          });
    }
  }
}
