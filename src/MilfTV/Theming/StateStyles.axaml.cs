using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace MilfTV.Theming;

/// <summary>Styles d'état placés après ceux du thème (voir StateStyles.axaml).</summary>
public partial class StateStyles : Styles
{
    public StateStyles() => AvaloniaXamlLoader.Load(this);
}
