using System;
using System.Collections.Generic;
using FortRise;
using Microsoft.Xna.Framework;
using TowerFall;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Les fatalities du profil : une case par fatality connue du mod Arcade. Plusieurs
  /// cases cochees = tirage au hasard parmi elles quand ce joueur acheve. Aucune case =
  /// le profil suit la liste cochee dans les reglages d'Arcade.
  /// </summary>
  public class UIProfileFatalities : CustomMenuState
  {
    private const float FirstRowY = 52f;
    private const float RowStep = 15f;
    private const float RowX = 20f;

    private ProfileData profile;

    public UIProfileFatalities(MainMenu main) : base(main)
    {
    }

    public override void Create()
    {
      MainMenu.MenuState editState = ModRegisters.MenuState<UIProfileEdit>();

      profile = UIProfilesMenu.Editing;
      string[] names = ArcadeImport.FatalityNames();

      if (profile == null || names.Length == 0)
      {
        MenuNav.Switch(Main, editState);
        return;
      }

      ScreenTitles.Apply(Main, ModRegisters.MenuState<UIProfileFatalities>());
      Main.BackState = MenuNav.Arrive(Main, editState);
      Main.TweenBGCameraToY(2);

      ScreenExtras.Add(Main, new UIPickerHeader(new Vector2(160f, 34f), profile.Name + " - FATALITY"));

      var rows = new List<UIMenuRow>();

      for (int i = 0; i < names.Length; i++)
      {
        string name = names[i];
        float y = FirstRowY + i * RowStep;
        var from = new Vector2(i % 2 == 0 ? -260f : 580f, y);

        var row = new UIMenuRow(new Vector2(RowX, y), from, MenuText.Safe(name.ToUpperInvariant()))
        {
          ContentWidth = 285f,
          RightText = () => Has(name) ? "[X]" : "[ ]",
          OnConfirmed = () => Toggle(name),
          OnLeft = () => Toggle(name),
          OnRight = () => Toggle(name),
        };

        rows.Add(row);
      }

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

      float lastY = FirstRowY + (rows.Count - 1) * RowStep;
      Main.MaxUICameraY = Math.Max(0f, lastY - 180f);
      MenuNav.Track(Main, rows);
      Main.ToStartSelected = rows[MenuNav.Resume(Main, rows.Count)];
    }

    public override void Destroy()
    {
      ScreenExtras.Clear();
    }

    private bool Has(string name)
    {
      return profile.Fatalities != null
          && profile.Fatalities.Exists(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
    }

    private void Toggle(string name)
    {
      profile.Fatalities ??= new List<string>();

      if (Has(name))
      {
        profile.Fatalities.RemoveAll(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
      }
      else
      {
        profile.Fatalities.Add(name);
      }

      if (profile.Fatalities.Count == 0)
      {
        profile.Fatalities = null;
      }

      ProfileStorage.Save();
      Sounds.ui_move1.Play(160f, 1f);
    }

    /// <summary>Libelle de la rubrique dans la fiche : ARCADE, le nom, ou le nombre.</summary>
    public static string Label(ProfileData profile)
    {
      List<string> chosen = profile?.Fatalities;
      if (chosen == null || chosen.Count == 0)
      {
        return "ARCADE";
      }

      return chosen.Count == 1 ? MenuText.Safe(chosen[0].ToUpperInvariant()) : chosen.Count + " RANDOM";
    }
  }
}
