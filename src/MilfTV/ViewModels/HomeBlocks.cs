using System.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using MilfTV.Core;
using MilfTV.Data;
using MilfTV.Localization;
using MilfTV.Theming;

namespace MilfTV.ViewModels;

/// <summary>Bloc de l'accueil affiché : son réglage (type, place, options) et son contenu, tiré de l'accueil.</summary>
public sealed partial class HomeBlockVm : ObservableObject
{
    public HomeBlockVm(HomeViewModel home, HomeBlock block)
    {
        Home = home;
        Block = block;
        Refresh();
    }

    public HomeViewModel Home { get; }
    public HomeBlock Block { get; }
    public string Type => Block.Type;
    public int Line => Block.Line;
    public int Span => Block.Span;

    /// <summary>Nom du bloc dans l'éditeur (« Reprendre la lecture », « Mise en avant »…).</summary>
    public string Name => BlockName(Type);

    public static string BlockName(string type) => Loc.T("HomeBlock." + type);

    public string Title => !string.IsNullOrWhiteSpace(Block.Title) ? Block.Title! : Type switch
    {
        "continue" => Loc.T("Ui.ReprendreLaLecture"),
        "series" => Loc.T("Home.SeriesInProgress"),
        "mylist" => Loc.T("Home.MyList"),
        "recommended" => Loc.T("Home.Recommended"),
        "because1" => Home.Because1Title ?? BlockName(Type),
        "because2" => Home.Because2Title ?? BlockName(Type),
        "favchannels" => Loc.T("Ui.VosChainesFavorites"),
        "recentchannels" => Loc.T("Ui.ChainesRecemmentRegardees"),
        "recentmovies" => Loc.T("Ui.FilmsAjoutesRecemment"),
        "recentseries" => Loc.T("Ui.SeriesAjouteesRecemment"),
        _ => BlockName(Type),
    };

    public bool ShowTitle => Block.ShowTitle;
    public bool IsChannels => Type is "favchannels" or "recentchannels";
    public bool IsRow => Type is not ("greeting" or "hero" or "shortcuts");

    /// <summary>Vignettes : poster, wide, mini (les chaînes ont leur propre vignette).</summary>
    public string Card => IsChannels ? "channel" : Block.Card ?? (Type == "continue" ? "wide" : "poster");
    public double Scale => Block.Size switch { "s" => 0.8, "l" => 1.25, _ => 1.0 };
    public bool IsGrid => Block.Arrange == "grid";
    public bool IsRail => !IsGrid;
    public bool ShowRail => IsRail && Cards.Count > 0;
    public bool ShowGrid => IsGrid && Cards.Count > 0;
    /// <summary>Bloc étroit (moitié de la largeur ou moins) : bandeau et raccourcis plus compacts.</summary>
    public bool IsNarrow => Span <= 6;

    public void NotifySpan()
    {
        OnPropertyChanged(nameof(Span));
        OnPropertyChanged(nameof(IsNarrow));
    }

    public bool IsSmall => Block.Size == "s";
    public bool IsLarge => Block.Size == "l";

    public double PosterWidth => Math.Round((Card == "mini" ? 116 : 164) * Scale);
    public double WideWidth => Math.Round(300 * Scale);
    public double WideHeight => Math.Round(168 * Scale);
    public double ChannelWidth => Math.Round(220 * Scale);

    /// <summary>Lien « Tout voir » de la rangée.</summary>
    public string? SeeAllTarget => Type switch { "favchannels" => "favorites", "recentmovies" => "movies", "recentseries" => "series", _ => null };
    public string SeeAllText => Type switch
    {
        "favchannels" => Loc.T("Ui.ToutVoir"), "recentmovies" => Loc.T("Ui.TousLesFilms"), "recentseries" => Loc.T("Ui.ToutesLesSeries"), _ => "",
    };
    public bool HasSeeAll => SeeAllTarget is not null && ShowTitle;

    private IEnumerable Source => Type switch
    {
        "continue" => Home.ContinueWatching,
        "series" => Home.SeriesInProgress,
        "mylist" => Home.MyList,
        "recommended" => Home.Recommended,
        "because1" => Home.Because1,
        "because2" => Home.Because2,
        "favchannels" => Home.FavoriteChannels,
        "recentchannels" => Home.RecentChannels,
        "recentmovies" => Home.RecentMovies,
        "recentseries" => Home.RecentSeries,
        _ => Array.Empty<object>(),
    };

    [ObservableProperty] private IReadOnlyList<HomeCard> _cards = Array.Empty<HomeCard>();

    /// <summary>Bloc avec du contenu (hors édition, les blocs vides sont masqués).</summary>
    public bool HasContent => Type switch
    {
        "greeting" or "shortcuts" => true,
        "hero" => Home.HasHero,
        "recommended" or "because1" or "because2" => Cards.Count > 0 && Home.Lib.Prefs.SuggestionsFromHistory,
        _ => Cards.Count > 0,
    };

    public bool IsShown => HasContent || Home.IsEditing;
    /// <summary>Édition : bloc vide pour l'instant (montré avec une explication).</summary>
    public bool ShowEmptyHint => Home.IsEditing && !HasContent;

    public void Refresh()
    {
        Cards = IsRow ? Source.Cast<object>().Take(Block.Max).Select(i => new HomeCard(i, this)).ToList() : Array.Empty<HomeCard>();
        foreach (var n in new[] { nameof(Title), nameof(HasContent), nameof(IsShown), nameof(ShowEmptyHint), nameof(Card), nameof(Scale),
                     nameof(IsGrid), nameof(IsRail), nameof(ShowRail), nameof(ShowGrid), nameof(IsNarrow), nameof(IsSmall), nameof(IsLarge), nameof(PosterWidth), nameof(WideWidth), nameof(WideHeight),
                     nameof(ChannelWidth), nameof(ShowTitle), nameof(HasSeeAll) })
            OnPropertyChanged(n);
    }
}

/// <summary>Élément d'une rangée de l'accueil, avec le bloc qui le montre (taille et style des vignettes).</summary>
public sealed class HomeCard(object item, HomeBlockVm block)
{
    public object Item { get; } = item;
    public HomeBlockVm Block { get; } = block;
    public CatalogItem? Catalog => Item as CatalogItem;
    public WatchEntry? Watch => Item as WatchEntry;
    public SeriesProgress? Progress => Item as SeriesProgress;
    public LiveChannel? Channel => Item as LiveChannel;

    /// <summary>Image et textes communs (vignettes larges).</summary>
    public string? ImageUrl => Item switch
    {
        CatalogItem c => (c as Series)?.Backdrop ?? c.ImageUrl,
        WatchEntry w => w.ImageUrl,
        SeriesProgress s => s.Series.Backdrop ?? s.Series.ImageUrl,
        _ => null,
    };
    public string Title => Item switch
    {
        CatalogItem c => TextNorm.SplitYear(TextNorm.StripPrefix(c.Name)).Title,
        WatchEntry w => w.Title,
        SeriesProgress s => TextNorm.StripPrefix(s.Series.Name),
        _ => "",
    };
    public string? Subtitle => Item switch
    {
        Movie m => m.YearText,
        Series s => s.YearText,
        WatchEntry w => w.DisplaySubtitle,
        SeriesProgress s => s.Label,
        _ => null,
    };
    /// <summary>Affiche (portrait) : celle de la série pour une série en cours.</summary>
    public string? PosterUrl => Item switch { SeriesProgress s => s.Series.ImageUrl, CatalogItem c => c.ImageUrl, WatchEntry w => w.ImageUrl, _ => null };
    public double PosterHeight => Math.Round(Block.PosterWidth * 1.5);
    public bool IsMini => Block.Card == "mini";
    public string Initials => Item switch { CatalogItem c => c.Initials, SeriesProgress s => s.Series.Initials, _ => Title.Length > 0 ? Title[..1].ToUpperInvariant() : "" };
    public string? Badge => Item switch { WatchEntry w => w.EpisodeBadge, SeriesProgress s => s.Badge, _ => null };
    public bool HasBadge => !string.IsNullOrEmpty(Badge);
    public double Progress100 => Item switch { WatchEntry w => w.Progress, SeriesProgress s => s.Progress, _ => 0 };
    public bool HasProgress => Item is WatchEntry or SeriesProgress;
    public string? State => Item switch { WatchEntry w => w.RemainingText, SeriesProgress s => s.State, _ => null };
}
