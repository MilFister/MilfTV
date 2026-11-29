using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace MilfTV.Views;

/// <summary>Mode compact (écran étroit de téléphone) : la coque Android met la classe « compact » sur sa racine.
/// Jamais actif sous Windows.</summary>
public static class Compact
{
    public const string ClassName = "compact";

    public static bool Is(Visual? v)
    {
        for (var p = v; p is not null; p = p.GetVisualParent())
            if (p is StyledElement { Classes: var c } && c.Contains(ClassName)) return true;
        return false;
    }
}
