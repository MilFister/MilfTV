namespace MilfTV.ViewModels;

/// <summary>Android : pas de scénarios de test pilotés par variables d'environnement (propres à la version Windows).</summary>
public static class DevScript
{
    public static readonly bool ToolsCompiled = false;
    public static bool IsEnabled => false;
    public static void TryRun(MainViewModel main) { }
}
