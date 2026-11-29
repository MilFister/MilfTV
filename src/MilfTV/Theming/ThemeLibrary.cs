using MilfTV.Data;

namespace MilfTV.Theming;

/// <summary>Thèmes de l'utilisateur : enregistrement dans les réglages (partagés par la configuration distante),
/// choix du thème du profil, et copie modifiable d'un thème intégré.</summary>
public static class ThemeLibrary
{
    /// <summary>Copie modifiable d'un thème (intégré ou couleur) : couleurs, arrondis et, s'il en a, tout le reste.</summary>
    public static ThemeDefinition EditableCopy(AppTheme theme, string? name = null)
    {
        ThemeDefinition def;
        if (theme is DefinedTheme d)
        {
            def = d.Definition.Clone();
            if (d.IsBuiltIn) { def.Name = d.Name; def.Author = null; }
        }
        else
        {
            static ThemePalette FromBuilt(AppTheme t, bool dark)
            {
                var c = t.Build(dark);
                return new ThemePalette
                {
                    Background = ThemeService.Hex(c["AppBg"]), Surface = ThemeService.Hex(c["Surface"]),
                    Text = ThemeService.Hex(c["TextPrimary"]), Accent = ThemeService.Hex(c["Accent"]),
                };
            }
            def = new ThemeDefinition { Name = theme.Name, Radius = theme.Radius, Dark = FromBuilt(theme, true), Light = FromBuilt(theme, false) };
        }
        def.Id = null;
        if (name is not null) def.Name = name;
        return def;
    }

    /// <summary>Enregistre un thème (nouveau : identifiant attribué) et met à jour la liste des thèmes.</summary>
    public static ThemeDefinition Save(ThemeDefinition def)
    {
        var s = SettingsStore.Current;
        def.Id ??= "custom:" + Guid.NewGuid().ToString("N")[..12];
        var i = s.CustomThemes.FindIndex(x => x.Id == def.Id);
        if (i >= 0) s.CustomThemes[i] = def; else s.CustomThemes.Add(def);
        ThemeService.SetCustomThemes(s.CustomThemes);
        SettingsStore.Save();
        return def;
    }

    /// <summary>Thème choisi pour le profil actif (et réglage général), appliqué aussitôt.</summary>
    public static void Select(string id)
    {
        var s = SettingsStore.Current;
        s.ColorTheme = id;
        if (Core.Library.Instance.Profile is { } p) p.Prefs.ColorTheme = id;
        SettingsStore.Save();
        ThemeService.Apply(Core.Library.Instance.Profile?.Prefs.ThemeMode ?? s.ThemeMode, id);
    }

    /// <summary>Thème modifiable correspondant au thème affiché : lui-même s'il est personnalisé, sinon une copie
    /// nommée « Nom (personnalisé) », enregistrée et choisie. Rend la définition à modifier.</summary>
    public static ThemeDefinition EnsureCustom()
    {
        if (ThemeService.Current is DefinedTheme { IsCustom: true } c) return c.Definition;
        var copy = EditableCopy(ThemeService.Current, Localization.Loc.T("ThemeEd.CopyName", ThemeService.Current.Name));
        Save(copy);
        Select(copy.Id!);
        return copy;
    }
}
