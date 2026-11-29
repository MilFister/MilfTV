using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using MilfTV.ViewModels;

namespace MilfTV.Views;

/// <summary>Modèle d'un bloc de l'accueil selon son type (« greeting », « hero », « shortcuts », sinon « row »).</summary>
public sealed class HomeBlockTemplates : IDataTemplate
{
    [Content] public Dictionary<string, IDataTemplate> Templates { get; } = new();

    public bool Match(object? data) => data is HomeBlockVm;

    public Control? Build(object? param)
    {
        if (param is not HomeBlockVm vm) return null;
        var key = Templates.ContainsKey(vm.Type) ? vm.Type : "row";
        return Templates.TryGetValue(key, out var t) ? t.Build(param) : null;
    }
}

/// <summary>Vignette d'une rangée selon le style du bloc et la nature de l'élément : affiche du catalogue (PosterCard),
/// petite affiche, vignette large, affiche d'une reprise ou d'une série en cours, chaîne.</summary>
public sealed class HomeCardTemplates : IDataTemplate
{
    [Content] public Dictionary<string, IDataTemplate> Templates { get; } = new();

    public bool Match(object? data) => data is HomeCard;

    public Control? Build(object? param)
    {
        if (param is not HomeCard card) return null;
        var key = card.Channel is not null ? "channel"
            : card.Block.Card == "wide" ? "wide"
            : card.Catalog is not null ? (card.Block.Card == "mini" ? "mini" : "poster")
            : "progress";
        return Templates.TryGetValue(key, out var t) ? t.Build(param) : null;
    }
}
