using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.Templates;

namespace MilfTV.Controls;

/// <summary>Menu contextuel créé à la première ouverture seulement :
/// &lt;Button ctl:MenuOnDemand.Template="{StaticResource CardMenu}"&gt; avec, dans les ressources,
/// &lt;Template x:Key="CardMenu"&gt;&lt;ContextMenu&gt;…&lt;/ContextMenu&gt;&lt;/Template&gt;.
/// Déclaré directement sur chaque élément d'une liste, le menu (et toutes ses entrées) serait construit pour
/// chacune des centaines d'affiches ou de chaînes, alors qu'on n'en ouvre presque jamais.</summary>
public static class MenuOnDemand
{
    public static readonly AttachedProperty<Template?> TemplateProperty =
        AvaloniaProperty.RegisterAttached<Control, Template?>("Template", typeof(MenuOnDemand));

    public static Template? GetTemplate(Control c) => c.GetValue(TemplateProperty);
    public static void SetTemplate(Control c, Template? v) => c.SetValue(TemplateProperty, v);

    static MenuOnDemand()
    {
        TemplateProperty.Changed.AddClassHandler<Control>((c, e) =>
        {
            c.RemoveHandler(Control.ContextRequestedEvent, OnContextRequested);
            if (e.NewValue is not null) c.AddHandler(Control.ContextRequestedEvent, OnContextRequested);
        });
    }

    private static void OnContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        // Menu déjà créé : il s'ouvre de lui-même (il écoute aussi cette demande).
        if (sender is not Control c || c.ContextMenu is not null || GetTemplate(c) is not { } template) return;
        if (template.Build() is not ContextMenu menu) return;
        c.ContextMenu = menu;
        menu.Open(c);
        e.Handled = true;
    }
}
