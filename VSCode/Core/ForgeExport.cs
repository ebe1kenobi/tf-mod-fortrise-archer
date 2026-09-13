using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using FortRise;
using Microsoft.Xna.Framework.Graphics;
using Monocle;

namespace TFModFortRiseArcher
{
  /// <summary>
  /// Ecrit un archer forge sous la forme d'un mod FortRise autonome.
  ///
  /// L'enregistrement a chaud sert a essayer ; l'export sert a garder. Un mod ecrit
  /// sur le disque passe par le chemin de chargement normal, celui que le mod de
  /// l'archer Brones valide deja, et il survit a la suppression du dessin dans la
  /// forge - il se partage, aussi, ce que rien d'autre ici ne permet.
  ///
  /// La forme produite est exactement celle du mod Brones, jusqu'aux noms de
  /// fichiers. Ce n'est pas de la deference : c'est la seule forme dont on sache
  /// qu'elle se charge.
  /// </summary>
  public static class ForgeExport
  {
    private const string Prefix = "Ebe1.Forge.";

    /// <summary>Racine des mods, a cote de laquelle FortRise range aussi les sauvegardes.</summary>
    public static string ModsRoot => Path.Combine(RiseCore.GameRootPath, "Mods");

    public static string DirOf(ForgeDesign design)
    {
      return Path.Combine(ModsRoot, Prefix + design.Name);
    }

    /// <summary>
    /// Ecrit le mod. Rend null si tout s'est bien passe, sinon la raison de l'echec -
    /// l'ecran l'affiche telle quelle, il n'y a rien a traduire en cours de route.
    /// </summary>
    public static string Write(ForgeDesign design)
    {
      if (design == null)
      {
        return "NO ARCHER";
      }

      if (!design.Buildable)
      {
        return "NAME OR STAND POSE MISSING";
      }

      ForgeArt art = ForgeBuild.Build(design);

      if (art == null)
      {
        return "BUILD FAILED";
      }

      // Toujours en x1 : un mod exporte se charge sans la forge, donc sans personne pour
      // confier a Upscale une texture plus fine qu'un sprite du jeu. Un dessin fin y
      // perd son detail mais garde la taille d'un archer.
      ForgeResolution.Fit(art, 1);

      try
      {
        string root = DirOf(design);
        string sprites = Path.Combine(root, "Content", "Atlas", "sprites");
        string name = design.Name;

        Directory.CreateDirectory(root);

        foreach (Piece piece in Pieces(art, name))
        {
          WritePng(piece.Image, sprites, piece.Folder, piece.File);
        }

        // Les pieces reprises au jeu restent en x1 : elles n'ont pas de version HD.
        WritePng(art.Bow, sprites, "player", name + "Bow.png");
        WritePng(art.BowRed, sprites, "player", name + "Bow_red.png");
        WritePng(art.BowBlue, sprites, "player", name + "Bow_blue.png");
        WritePng(art.Aimer, sprites, "aimers", name + ".png");
        WritePng(art.Gem, sprites, "pickups", name + "Gem.png");
        WritePng(art.MenuGem, sprites, "portraits", "gem" + name + ".png");

        WriteHd(design, root);
        WriteVoice(design, root);
        WriteMusic(design, root);

        WriteText(Path.Combine(root, "meta.json"), Meta(design));

        string gameData = Path.Combine(root, "Content", "Atlas", "GameData");
        string spriteData = Path.Combine(root, "Content", "Atlas", "SpriteData");

        WriteText(Path.Combine(gameData, "archerData.xml"), ArcherXml(design));
        WriteText(Path.Combine(spriteData, "spriteData.xml"),
            SpriteXml(design, art));
        WriteText(Path.Combine(spriteData, "corpseSpriteData.xml"), CorpseXml(design, art.Frame));
        WriteText(Path.Combine(spriteData, "menuSpriteData.xml"), MenuXml(design));

        if (art.Substituted.Count > 0)
        {
          Log.Info($"[Forge] {name} exporte avec des poses comblees par la pose debout - "
                   + string.Join(", ", art.Substituted));
        }

        Log.Info($"[Forge] {name} exporte dans {root}");
        return null;
      }
      catch (Exception e)
      {
        Log.Error($"[Forge] export de {design.Name} impossible : {e}");
        return "WRITE FAILED";
      }
    }

    // ------------------------------------------------------------------
    // Planches, et leurs versions HD
    // ------------------------------------------------------------------

    /// <summary>Une planche qui suit la finesse du dessin, et sa place dans le mod.</summary>
    private readonly record struct Piece(ForgeImage Image, string Folder, string File, string Atlas);

    /// <summary>
    /// Les planches qui suivent la finesse du dessin, une seule liste pour la version x1
    /// et les versions HD : deux listes finiraient par diverger, et une planche oubliee
    /// dans l'une resterait en x1 au milieu d'un archer en x2.
    ///
    /// Les portraits vont dans l'atlas des menus, le reste dans l'atlas principal :
    /// c'est la que le chargeur d'archers de FortRise les range.
    /// </summary>
    private static List<Piece> Pieces(ForgeArt art, string name)
    {
      var pieces = new List<Piece>
      {
        new(art.Body, "player", name + ".png", "Atlas"),
        new(art.BodyRed, "player", name + "_red.png", "Atlas"),
        new(art.BodyBlue, "player", name + "_blue.png", "Atlas"),

        new(art.Corpse, "player/corpses", name + "-normal.png", "Atlas"),
        new(art.CorpseRed, "player/corpses", name + "-redTeam.png", "Atlas"),
        new(art.CorpseBlue, "player/corpses", name + "-blueTeam.png", "Atlas"),
        new(art.CorpseFlash, "player/corpses", name + "-flash.png", "Atlas"),

        new(art.HeadNoHat, "player/head", name + "NoHat.png", "Atlas"),
        new(art.HeadNoHatRed, "player/head", name + "NoHat_red.png", "Atlas"),
        new(art.HeadNoHatBlue, "player/head", name + "NoHat_blue.png", "Atlas"),

        new(art.HeadNormal, "player/head", name + "Normal.png", "Atlas"),
        new(art.HeadNormalRed, "player/head", name + "Normal_red.png", "Atlas"),
        new(art.HeadNormalBlue, "player/head", name + "Normal_blue.png", "Atlas"),

        new(art.HeadCrown, "player/head", name + "Crown.png", "Atlas"),
        new(art.HeadCrownRed, "player/head", name + "Crown_red.png", "Atlas"),
        new(art.HeadCrownBlue, "player/head", name + "Crown_blue.png", "Atlas"),

        new(art.Statue, "player/statues", name + ".png", "Atlas"),
        new(art.PortraitNotJoined, "portraits", "notJoined" + name + ".png", "MenuAtlas"),
        new(art.PortraitJoined, "portraits", "joined" + name + ".png", "MenuAtlas"),
        new(art.PortraitWin, "portraits", "win" + name + ".png", "MenuAtlas"),
        new(art.PortraitLose, "portraits", "lose" + name + ".png", "MenuAtlas")
      };

      // Le chapeau est facultatif : son absence est un choix, pas une piece
      // manquante. L'ecrire sans garde ferait trois erreurs au journal a chaque
      // export d'archer tete nue - c'est-a-dire presque a chaque fois.
      if (art.Hat != null)
      {
        pieces.Add(new(art.Hat, "player/hat", name + ".png", "Atlas"));
        pieces.Add(new(art.HatRed, "player/hat", name + "_red.png", "Atlas"));
        pieces.Add(new(art.HatBlue, "player/hat", name + "_blue.png", "Atlas"));
      }

      return pieces;
    }

    /// <summary>
    /// Les versions HD d'un dessin fin : une par finesse, de x2 jusqu'a celle du dessin.
    ///
    /// **Un mod exporte n'a pas de code**, donc personne pour fabriquer ses planches a la
    /// finesse de la session comme le fait l'essai en jeu. On les fabrique donc toutes
    /// d'avance : la version x1 a sa place ordinaire, que FortRise charge et qui garde la
    /// taille d'un archer sans Upscale ; les autres sous Content/Upscale, avec le fichier
    /// hd.xml qui les decrit. Upscale y prend la plus fine qui tient dans son rendu.
    ///
    /// Les tailles d'images y sont en TEXELS, les origines ne sont pas repetees : celles
    /// de la version x1 sont deja en pixels du jeu, ce qu'Upscale attend.
    /// </summary>
    private static void WriteHd(ForgeDesign design, string root)
    {
      string dir = Path.Combine(root, "Content", "Upscale");

      // L'export se rejoue : un dessin repasse en x1 ne doit pas garder ses anciennes
      // versions HD, qu'Upscale continuerait de mettre en place.
      if (Directory.Exists(dir))
      {
        Directory.Delete(dir, true);
      }

      int scale = design.ArtScaleOrOne;

      if (scale <= 1)
      {
        return;
      }

      string name = design.Name;
      var xml = new StringBuilder();

      xml.AppendLine("<Upscale>");
      xml.AppendLine();
      xml.AppendLine("  <!--");
      xml.AppendLine("    Versions HD de cet archer, lues par le mod Upscale : il retient la plus");
      xml.AppendLine("    fine qui tient dans son rendu, et laisse la version x1 sinon. Les tailles");
      xml.AppendLine("    d'images sont en texels de chaque version ; les origines restent celles");
      xml.AppendLine("    de spriteData.xml, en pixels du jeu. Produit par la forge du mod Archer.");
      xml.AppendLine("  -->");

      for (int factor = 2; factor <= scale; factor++)
      {
        ForgeArt art = ForgeResolution.Fit(ForgeBuild.Build(design), factor);

        if (art == null)
        {
          Log.Error($"[Forge] {name} : version x{factor} impossible a fabriquer");
          continue;
        }

        string hd = $"Content/Upscale/x{factor}/sprites";
        string sprites = Path.Combine(root, "Content", "Upscale", "x" + factor, "sprites");

        xml.AppendLine();
        xml.AppendLine($"  <Set factor=\"{factor}\">");

        foreach (Piece piece in Pieces(art, name))
        {
          if (piece.Image == null)
          {
            continue;
          }

          WritePng(piece.Image, sprites, piece.Folder, piece.File);

          xml.AppendLine($"    <Texture atlas=\"{piece.Atlas}\""
                         + $" path=\"Content/Atlas/sprites/{piece.Folder}/{piece.File}\""
                         + $" hd=\"{hd}/{piece.Folder}/{piece.File}\"/>");
        }

        string frame = $"frameWidth=\"{art.Frame.Width}\" frameHeight=\"{art.Frame.Height}\"";

        foreach (string id in new[] { name, name + "NoHat", name + "Normal", name + "Crown" })
        {
          xml.AppendLine($"    <Sprite data=\"Main\" id=\"{id}\" {frame}/>");
        }

        xml.AppendLine($"    <Sprite data=\"Corpse\" id=\"{name}Corpse\" {frame}/>");
        xml.AppendLine("  </Set>");
      }

      xml.AppendLine();
      xml.AppendLine("</Upscale>");

      WriteText(Path.Combine(dir, "hd.xml"), xml.ToString());
    }

    // ------------------------------------------------------------------
    // Fichiers
    // ------------------------------------------------------------------

    private static void WritePng(ForgeImage image, string root, string folder, string file)
    {
      if (image == null)
      {
        // Une piece absente - une region d'atlas qui a change de nom, par exemple -
        // ne doit pas faire echouer l'export entier. Le mod se chargera avec un arc
        // manquant, ce qui se voit et se corrige, plutot que pas du tout.
        Log.Error($"[Forge] {file} absente, ignoree a l'export");
        return;
      }

      string dir = Path.Combine(root, folder.Replace('/', Path.DirectorySeparatorChar));
      Directory.CreateDirectory(dir);

      Texture2D texture = null;

      try
      {
        texture = new Texture2D(Engine.Instance.GraphicsDevice, image.Width, image.Height);
        texture.SetData(image.Pixels);

        using FileStream stream = File.Create(Path.Combine(dir, file));
        texture.SaveAsPng(stream, image.Width, image.Height);
      }
      finally
      {
        try { texture?.Dispose(); } catch { }
      }
    }

    /// <summary>
    /// Recopie dans le mod les sons assignes.
    ///
    /// Le chargeur ne cherche pas les fichiers sous leur nom d'origine mais sous le
    /// motif declare dans SFX : chaque WAV est donc renomme d'apres son action. Les
    /// sons a variantes se cherchent en plus numerotes - READY_01.wav et non
    /// READY.wav - et un fichier mal nomme est ignore sans un mot.
    /// </summary>
    private static void WriteVoice(ForgeDesign design, string root)
    {
      string dir = Path.Combine(root, "Content", "SFX");

      // L'export se rejoue : un son retire du dessin doit disparaitre du mod, sans
      // quoi il continuerait d'etre joue.
      if (Directory.Exists(dir))
      {
        Directory.Delete(dir, true);
      }

      if (ForgeVoice.AssignedCount(design) == 0)
      {
        return;
      }

      Directory.CreateDirectory(dir);

      foreach (ForgeVoiceAction action in ForgeVoice.Actions)
      {
        string source = ForgeVoice.PathOf(design, action.Key);

        if (source != null)
        {
          File.Copy(source, Path.Combine(dir, ForgeVoice.ExportName(action)), true);
        }
      }
    }

    /// <summary>
    /// Recopie la musique de victoire apportee.
    ///
    /// Contrairement aux sons, le fichier garde son nom : c'est le chemin cite dans
    /// archerData.xml qui le designe, et le chargeur d'archer enregistre la piste
    /// depuis ce chemin. Aucun content.json n'est necessaire.
    /// </summary>
    private static void WriteMusic(ForgeDesign design, string root)
    {
      string dir = Path.Combine(root, "Content", "Music");

      // L'export se rejoue : une musique changee ne doit pas laisser l'ancienne
      // derriere elle, ou le mod grossirait a chaque essai.
      if (Directory.Exists(dir))
      {
        Directory.Delete(dir, true);
      }

      string source = ForgeMusic.FilePathOf(design);

      if (source == null)
      {
        return;
      }

      Directory.CreateDirectory(dir);
      File.Copy(source, Path.Combine(dir, Path.GetFileName(source)), true);
    }

    private static void WriteText(string path, string content)
    {
      string dir = Path.GetDirectoryName(path);

      if (!string.IsNullOrEmpty(dir))
      {
        Directory.CreateDirectory(dir);
      }

      File.WriteAllText(path, content, new UTF8Encoding(false));
    }

    // ------------------------------------------------------------------
    // Descriptions
    // ------------------------------------------------------------------

    private static string Meta(ForgeDesign design)
    {
      return "{\n"
             + $"  \"name\": \"{Prefix}{design.Name}\",\n"
             + "  \"version\": \"1.0.0\",\n"
             + "  \"author\": \"forge\",\n"
             + $"  \"description\": \"Archer forge : {Escape(design.Name0)} {Escape(design.Name1)}\",\n"
             + "  \"dependencies\": [\n"
             + "    { \"name\": \"FortRise\", \"version\": \"5.3.3\" },\n"
             // FortRise.Content est CE QUI LIT archerData.xml : c'est son ArcherLoader
             // qui inscrit les archers. Sans cette ligne le mod se chargeait bien - il
             // apparaissait meme dans les reglages - mais ses archers n'existaient
             // nulle part : ni au rollcall, ni dans la liste d'un profil. Un mod muet
             // plutot qu'un mod casse, donc rien dans le journal pour le dire.
             //
             // Version 5.3.0 et non 5.3.3 : c'est celle que declarent les mods
             // d'archers qui marchent - Celeste, et l'extraction des archers du jeu.
             // Exiger plus haut que ce qui est installe ferait echouer la dependance.
             + "    { \"name\": \"FortRise.Content\", \"version\": \"5.3.0\" }\n"
             + "  ]\n"
             + "}\n";
    }

    private static string ArcherXml(ForgeDesign design)
    {
      string name = design.Name;
      var xml = new StringBuilder();

      xml.AppendLine("<Archers>");
      xml.AppendLine();
      xml.AppendLine("  <!--");
      xml.AppendLine("    Archer produit par la forge du mod Profiles. Ce fichier se reecrit a");
      xml.AppendLine("    chaque export : le modifier a la main ne survit pas.");
      xml.AppendLine();
      xml.AppendLine("    StartNoHat vaut True et HeadNormal pointe sur la tete vide : le");
      xml.AppendLine("    personnage porte deja sa tete dans son corps, lui en poser une seconde");
      xml.AppendLine("    par-dessus serait absurde. Le seul effet de jeu perdu est le chapeau qui");
      xml.AppendLine("    s'envole quand on est touche.");
      xml.AppendLine("  -->");
      xml.AppendLine();
      xml.AppendLine($"  <Archer id=\"{name}\">");
      xml.AppendLine($"    <Name0>{Escape(design.Name0)}</Name0>");
      xml.AppendLine($"    <Name1>{Escape(design.Name1)}</Name1>");
      xml.AppendLine($"    <ColorA>{design.ColorA}</ColorA>");
      xml.AppendLine($"    <ColorB>{design.ColorB}</ColorB>");
      xml.AppendLine($"    <LightbarColor>{design.ColorA}</LightbarColor>");
      xml.AppendLine($"    <Aimer>Content/Atlas/sprites/aimers/{name}.png</Aimer>");
      xml.AppendLine($"    <Corpse>@{name}Corpse</Corpse>");
      xml.AppendLine("    <Gender>Male</Gender>");

      // Tete nue SAUF si un chapeau a ete choisi : declarer les deux donnerait un
      // archer qui ne perd jamais son chapeau, donc un chapeau invisible.
      bool hat = design.PickOf("hat_normal") != null;
      xml.AppendLine($"    <StartNoHat>{(hat ? "False" : "True")}</StartNoHat>");

      if (hat)
      {
        xml.AppendLine();
        xml.AppendLine("    <Hat>");
        xml.AppendLine($"      <Normal>Content/Atlas/sprites/player/hat/{name}.png</Normal>");
        xml.AppendLine($"      <Blue>Content/Atlas/sprites/player/hat/{name}_blue.png</Blue>");
        xml.AppendLine($"      <Red>Content/Atlas/sprites/player/hat/{name}_red.png</Red>");
        xml.AppendLine("    </Hat>");
      }

      // Le chargeur ne fournit aucune valeur par defaut a ce champ, et le jeu
      // interroge un dictionnaire avec : absent, il fait tomber la fin du round.
      //
      // Une musique apportee se cite par son chemin dans le mod : le chargeur
      // d'archer enregistre lui-meme la piste quand ce chemin existe. C'est la
      // seule chose que l'export sait faire et que l'essai a chaud ne sait pas.
      string music = ForgeMusic.ExportPath(design) ?? ForgeMusic.Resolve(design);
      xml.AppendLine($"    <VictoryMusic>{music}</VictoryMusic>");
      xml.AppendLine();
      xml.Append(VoiceXml(design));
      xml.AppendLine("    <Sprites>");
      xml.AppendLine($"      <Body>@{name}</Body>");
      xml.AppendLine($"      <HeadNormal>@{name}Normal</HeadNormal>");
      xml.AppendLine($"      <HeadNoHat>@{name}NoHat</HeadNoHat>");
      xml.AppendLine($"      <HeadCrown>@{name}Crown</HeadCrown>");
      xml.AppendLine($"      <Bow>@{name}Bow</Bow>");
      xml.AppendLine("    </Sprites>");
      xml.AppendLine();
      xml.AppendLine("    <Portraits>");
      xml.AppendLine($"      <NotJoined>Content/Atlas/sprites/portraits/notJoined{name}.png</NotJoined>");
      xml.AppendLine($"      <Joined>Content/Atlas/sprites/portraits/joined{name}.png</Joined>");
      xml.AppendLine($"      <Win>Content/Atlas/sprites/portraits/win{name}.png</Win>");
      xml.AppendLine($"      <Lose>Content/Atlas/sprites/portraits/lose{name}.png</Lose>");
      xml.AppendLine("    </Portraits>");
      xml.AppendLine();
      xml.AppendLine("    <Statue>");
      xml.AppendLine($"      <Image>Content/Atlas/sprites/player/statues/{name}.png</Image>");
      xml.AppendLine($"      <Glow>Content/Atlas/sprites/player/statues/{name}.png</Glow>");
      xml.AppendLine("    </Statue>");
      xml.AppendLine();
      xml.AppendLine("    <Gems>");
      xml.AppendLine($"      <Menu>@Gem{name}Menu</Menu>");
      xml.AppendLine($"      <Gameplay>@Gem{name}</Gameplay>");
      xml.AppendLine("    </Gems>");
      xml.AppendLine();
      xml.AppendLine("    <Breathing>");
      xml.AppendLine("      <Offset x=\"10\" y=\"-4\"/>");
      xml.AppendLine("      <DuckingOffset x=\"10\" y=\"1\"/>");
      xml.AppendLine("      <Interval>120</Interval>");
      xml.AppendLine("    </Breathing>");
      xml.AppendLine();
      xml.AppendLine();
      xml.AppendLine("  </Archer>");
      xml.AppendLine();
      xml.AppendLine("</Archers>");

      return xml.ToString();
    }

    /// <summary>
    /// La voix : un repli, et les fichiers qui le remplacent action par action.
    ///
    /// Le motif {action} est ce que le chargeur remplace par la cle de chaque son.
    /// SFXFallback n'a d'effet QUE lorsque SFX est un chemin - avec un entier, le
    /// chargeur reprend la voix entiere de l'archer designe et ne cherche aucun
    /// fichier. On ecrit donc l'une ou l'autre forme, jamais les deux.
    /// </summary>
    private static string VoiceXml(ForgeDesign design)
    {
      var xml = new StringBuilder();

      if (ForgeVoice.AssignedCount(design) == 0)
      {
        xml.AppendLine($"    <SFX>{design.VoiceFallback}</SFX>");
        xml.AppendLine();
        return xml.ToString();
      }

      xml.AppendLine("    <SFX>Content/SFX/{action}.wav</SFX>");
      xml.AppendLine($"    <SFXFallback>{design.VoiceFallback}</SFXFallback>");
      xml.AppendLine();
      return xml.ToString();
    }

    private static string SpriteXml(ForgeDesign design, ForgeArt art)
    {
      ForgeFrame frame = art.Frame;
      bool hasHead = art.HasHead;
      string name = design.Name;
      var xml = new StringBuilder();

      xml.AppendLine("<SpriteData>");
      xml.AppendLine();
      xml.AppendLine("  <!--");
      xml.AppendLine("    Produit par la forge. La taille des images n'est pas une constante : elle");
      xml.AppendLine("    est mesuree sur les poses choisies, de facon que rien ne soit rogne. Les");
      xml.AppendLine("    archers d'origine tiennent dans 20x20, un personnage Broforce demande 24,");
      xml.AppendLine("    une planche plus grande demandera davantage.");
      xml.AppendLine();
      xml.AppendLine("    L'origine est le point du dessin que le jeu pose sur la position de");
      xml.AppendLine("    l'entite : les pieds, et deux pixels a droite du centre du corps - c'est");
      xml.AppendLine("    ainsi que sont cales tous les archers du jeu, arc devant eux.");
      xml.AppendLine("  -->");
      xml.AppendLine();
      xml.AppendLine($"  <sprite_string id=\"{name}\">");
      xml.AppendLine($"    <Texture>Content/Atlas/sprites/player/{name}.png</Texture>");
      xml.AppendLine($"    <RedTexture>Content/Atlas/sprites/player/{name}_red.png</RedTexture>");
      xml.AppendLine($"    <BlueTexture>Content/Atlas/sprites/player/{name}_blue.png</BlueTexture>");
      xml.AppendLine($"    <FrameWidth>{frame.Width}</FrameWidth>");
      xml.AppendLine($"    <FrameHeight>{frame.Height}</FrameHeight>");
      xml.AppendLine($"    <OriginX>{frame.OriginX}</OriginX>");
      xml.AppendLine($"    <OriginY>{frame.OriginY}</OriginY>");
      xml.AppendLine("    <X>0</X>");
      xml.AppendLine("    <Y>8</Y>");
      xml.AppendLine();
      xml.AppendLine("    <!--");
      xml.AppendLine("      Faut-il dessiner la tete pendant la glissade d'esquive ? Non quand le");
      xml.AppendLine("      corps la porte deja - en poser une seconde par-dessus en ferait deux -");
      xml.AppendLine("      oui quand elle est fournie a part. Un archer importe garde la reponse");
      xml.AppendLine("      de son mod d'origine.");
      xml.AppendLine("    -->");
      xml.AppendLine($"    <SlideHead>{((design.SlideHead ?? hasHead) ? "True" : "False")}</SlideHead>");
      xml.AppendLine();
      xml.AppendLine("    <Animations>");
      xml.AppendLine("      <Anim id=\"stand\" frames=\"0\"/>");
      xml.AppendLine("      <Anim id=\"run\" delay=\".06\" frames=\"2,1,2,3\" loop=\"True\"/>");
      xml.AppendLine("      <Anim id=\"jump\" delay=\".06\" frames=\"5\" loop=\"False\"/>");
      xml.AppendLine("      <Anim id=\"fall\" delay=\".06\" frames=\"6\" loop=\"True\"/>");
      xml.AppendLine("      <Anim id=\"glide\" delay=\".06\" frames=\"6\" loop=\"True\"/>");
      xml.AppendLine("      <Anim id=\"ledge\" frames=\"4\"/>");
      xml.AppendLine("      <Anim id=\"dodge\" delay=\".1\" frames=\"7\"/>");
      xml.AppendLine("      <Anim id=\"duck\" frames=\"9\"/>");
      xml.AppendLine("      <Anim id=\"slide_nohat\" frames=\"8\"/>");
      xml.AppendLine("      <Anim id=\"slide_normal\" frames=\"10\"/>");
      xml.AppendLine("      <Anim id=\"slide_crown\" frames=\"11\"/>");
      xml.AppendLine("    </Animations>");
      xml.AppendLine("    <!--");
      xml.AppendLine("      Une valeur par image du corps : la hauteur a laquelle le jeu accroche");
      xml.AppendLine("      la tete. Obligatoire - Player le lit sans verifier qu'il existe - et");
      xml.AppendLine("      indexe sans borne par l'image courante : un tableau plus court que la");
      xml.AppendLine("      planche fait tomber le jeu en plein match.");
      xml.AppendLine("    -->");
      // Le cas "le dessin porte sa propre tete" doit passer ici aussi : sans lui, un
      // archer a tete exporte sortirait avec les hauteurs relevees sur les planches
      // Broforce, qui n'ont rien a voir avec l'ancre de son cadre.
      xml.AppendLine("    <HeadYOrigins>"
                     + string.Join(",", art.HeadYOrigins(design))
                     + "</HeadYOrigins>");
      xml.AppendLine("  </sprite_string>");
      xml.AppendLine();

      AppendHeadSprite(xml, name, "NoHat", 7, frame);
      AppendHeadSprite(xml, name, "Normal", 8, frame);
      AppendHeadSprite(xml, name, "Crown", 8, frame);

      xml.AppendLine("  <!--");
      xml.AppendLine("    Arc repris du jeu et repeint. Meme decoupage que l'original :");
      xml.AppendLine("    2 colonnes de 12x10 sur 3 rangees.");
      xml.AppendLine("  -->");
      xml.AppendLine();
      xml.AppendLine($"  <sprite_string id=\"{name}Bow\">");
      xml.AppendLine($"    <Texture>Content/Atlas/sprites/player/{name}Bow.png</Texture>");
      xml.AppendLine($"    <RedTexture>Content/Atlas/sprites/player/{name}Bow_red.png</RedTexture>");
      xml.AppendLine($"    <BlueTexture>Content/Atlas/sprites/player/{name}Bow_blue.png</BlueTexture>");
      xml.AppendLine("    <FrameWidth>12</FrameWidth>");
      xml.AppendLine("    <FrameHeight>10</FrameHeight>");
      xml.AppendLine("    <OriginX>2</OriginX>");
      xml.AppendLine("    <OriginY>5</OriginY>");
      xml.AppendLine("    <X>0</X>");
      xml.AppendLine("    <Y>-2</Y>");
      xml.AppendLine("    <DownY>1</DownY>");
      xml.AppendLine("    <Animations>");
      xml.AppendLine("      <Anim id=\"idle\" frames=\"2\"/>");
      xml.AppendLine("      <Anim id=\"drawn\" loop=\"False\" delay=\".04\" frames=\"1,0\"/>");
      xml.AppendLine("      <Anim id=\"drawnEmpty\" frames=\"4\"/>");
      xml.AppendLine("    </Animations>");
      xml.AppendLine("  </sprite_string>");
      xml.AppendLine();
      xml.AppendLine("  <!-- Gemme de jeu, reprise et repeinte comme l'arc. -->");
      xml.AppendLine();
      xml.AppendLine($"  <sprite_int id=\"Gem{name}\">");
      xml.AppendLine($"    <Texture>Content/Atlas/sprites/pickups/{name}Gem.png</Texture>");
      xml.AppendLine("    <FrameWidth>10</FrameWidth>");
      xml.AppendLine("    <FrameHeight>10</FrameHeight>");
      xml.AppendLine("    <OriginX>5</OriginX>");
      xml.AppendLine("    <OriginY>5</OriginY>");
      xml.AppendLine("    <Animations>");
      xml.AppendLine("      <Anim id=\"0\" delay=\".1\" loop=\"True\" frames=\"0,1,2,3,4,5,6,7\"/>");
      xml.AppendLine("    </Animations>");
      xml.AppendLine("  </sprite_int>");
      xml.AppendLine();
      xml.AppendLine("</SpriteData>");

      return xml.ToString();
    }

    /// <summary>
    /// Une planche de tete, vide.
    ///
    /// Le jeu exige les treize animations meme si elles pointent toutes sur du vide.
    /// Les ecrire n'est pas une precaution : sans elles le sprite ne se construit pas.
    /// </summary>
    private static void AppendHeadSprite(
        StringBuilder xml, string name, string suffix, int y, ForgeFrame frame)
    {
      string path = $"Content/Atlas/sprites/player/head/{name}{suffix}";

      xml.AppendLine($"  <sprite_string id=\"{name}{suffix}\">");
      xml.AppendLine($"    <Texture>{path}.png</Texture>");
      xml.AppendLine($"    <RedTexture>{path}_red.png</RedTexture>");
      xml.AppendLine($"    <BlueTexture>{path}_blue.png</BlueTexture>");
      // Au cadre du CORPS et non aux 10x10 des archers d'origine : la planche ecrite
      // juste a cote est faite de la meme facon, images du corps et images de tete
      // cadrees dans la meme fenetre. Declarer 10x10 la decouperait en morceaux.
      //
      // OriginY est sans effet - Player l'ecrase a chaque image avec HeadYOrigins -
      // mais on l'ecrit juste quand meme : un fichier qui ment finit par etre lu.
      xml.AppendLine($"    <FrameWidth>{frame.Width}</FrameWidth>");
      xml.AppendLine($"    <FrameHeight>{frame.Height}</FrameHeight>");
      xml.AppendLine($"    <OriginX>{frame.OriginX}</OriginX>");
      xml.AppendLine($"    <OriginY>{frame.OriginY}</OriginY>");
      xml.AppendLine("    <X>0</X>");
      xml.AppendLine($"    <Y>{y.ToString(CultureInfo.InvariantCulture)}</Y>");
      xml.AppendLine("    <Animations>");

      foreach (string anim in HeadAnimations)
      {
        xml.AppendLine($"      <Anim id=\"{anim.Split(':')[0]}\" frames=\"{anim.Split(':')[1]}\"/>");
      }

      xml.AppendLine("    </Animations>");
      xml.AppendLine("  </sprite_string>");
      xml.AppendLine();
    }

    private static readonly string[] HeadAnimations =
    {
      "idle:0", "lookUp:1", "lookDown:2", "lookBack:3",
      "idleFall:0", "lookUpFall:1", "lookDownFall:2", "lookBackFall:3",
      "idleJump:0", "lookUpJump:1", "lookDownJump:2", "lookBackJump:3",
      "duck:4"
    };

    /// <summary>
    /// Le cadavre, dans son propre fichier.
    ///
    /// Il vit ici et nulle part ailleurs : le chargeur de FortRise range chaque
    /// entree selon le FICHIER qui la contient, pas selon sa forme. PlayerCorpse les
    /// cherche dans TFGame.CorpseSpriteData ; declare dans spriteData.xml, le cadavre
    /// serait introuvable et le jeu tomberait a la premiere mort.
    /// </summary>
    private static string CorpseXml(ForgeDesign design, ForgeFrame frame)
    {
      string name = design.Name;
      var xml = new StringBuilder();

      xml.AppendLine("<SpriteData>");
      xml.AppendLine();
      xml.AppendLine($"  <sprite_string id=\"{name}Corpse\">");
      xml.AppendLine($"    <Texture>Content/Atlas/sprites/player/corpses/{name}-normal.png</Texture>");
      xml.AppendLine($"    <BlueTeam>Content/Atlas/sprites/player/corpses/{name}-blueTeam.png</BlueTeam>");
      xml.AppendLine($"    <RedTeam>Content/Atlas/sprites/player/corpses/{name}-redTeam.png</RedTeam>");
      xml.AppendLine($"    <Flash>Content/Atlas/sprites/player/corpses/{name}-flash.png</Flash>");
      xml.AppendLine($"    <FrameWidth>{frame.Width}</FrameWidth>");
      xml.AppendLine($"    <FrameHeight>{frame.Height}</FrameHeight>");
      xml.AppendLine();
      xml.AppendLine("    <!--");
      xml.AppendLine("      L'ancre est celle du corps, le cadavre etant fabrique dans le meme");
      xml.AppendLine("      cadre. Le jeu ne la demande pas ici, mais la forge la relit a l'import :");
      xml.AppendLine("      sans elle, un cadavre repris se reposerait de travers.");
      xml.AppendLine("    -->");
      xml.AppendLine($"    <OriginX>{frame.OriginX}</OriginX>");
      xml.AppendLine($"    <OriginY>{frame.OriginY}</OriginY>");
      xml.AppendLine("    <Animations>");
      xml.AppendLine("      <Anim id=\"ground\" frames=\"0\"/>");
      xml.AppendLine("      <Anim id=\"fall\" frames=\"1\"/>");
      xml.AppendLine("      <Anim id=\"pinned\" frames=\"2\"/>");
      xml.AppendLine("      <Anim id=\"slouched\" frames=\"3\"/>");
      xml.AppendLine("      <Anim id=\"flying\" frames=\"4\"/>");
      xml.AppendLine("      <Anim id=\"ledge\" frames=\"5\"/>");
      xml.AppendLine("    </Animations>");
      xml.AppendLine("  </sprite_string>");
      xml.AppendLine();
      xml.AppendLine("</SpriteData>");

      return xml.ToString();
    }

    /// <summary>
    /// Les images de l'animation allumee de la gemme du rollcall.
    ///
    /// Les neuf premieres tournent, puis la premiere se repete une trentaine de fois.
    /// Ce n'est pas une maladresse recopiee : c'est ainsi que le jeu fait attendre
    /// entre deux scintillements, la boucle etant le seul temporisateur dont un
    /// sprite dispose.
    /// </summary>
    private const string MenuGemOnFrames =
        "1,2,3,4,5,6,7,8,9,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1";

    /// <summary>
    /// La gemme du rollcall.
    ///
    /// Meme piege que le cadavre, dans l'autre sens : c'est un sprite_string de
    /// menuSpriteData.xml, lu par ArcherPortrait.InitGem par GetSpriteString.
    /// Declaree en sprite_int ou dans le mauvais fichier, elle est introuvable de la,
    /// et le jeu tombe des qu'on arrive sur l'archer.
    /// </summary>
    private static string MenuXml(ForgeDesign design)
    {
      string name = design.Name;
      var xml = new StringBuilder();

      xml.AppendLine("<SpriteData>");
      xml.AppendLine();
      xml.AppendLine($"  <sprite_string id=\"Gem{name}Menu\">");
      xml.AppendLine($"    <Texture>Content/Atlas/sprites/portraits/gem{name}.png</Texture>");
      xml.AppendLine("    <FrameWidth>20</FrameWidth>");
      xml.AppendLine("    <FrameHeight>20</FrameHeight>");
      xml.AppendLine("    <OriginX>10</OriginX>");
      xml.AppendLine("    <OriginY>10</OriginY>");
      xml.AppendLine("    <Y>60</Y>");
      xml.AppendLine("    <Animations>");
      xml.AppendLine("      <Anim id=\"off\" frames=\"0\"/>");
      xml.AppendLine($"      <Anim id=\"on\" delay=\".06\" loop=\"True\" frames=\"{MenuGemOnFrames}\"/>");
      xml.AppendLine("    </Animations>");
      xml.AppendLine("  </sprite_string>");
      xml.AppendLine();
      xml.AppendLine("</SpriteData>");

      return xml.ToString();
    }

    private static string Escape(string text)
    {
      if (string.IsNullOrEmpty(text))
      {
        return "";
      }

      return text
          .Replace("&", "&amp;")
          .Replace("<", "&lt;")
          .Replace(">", "&gt;")
          .Replace("\"", "&quot;");
    }
  }
}
