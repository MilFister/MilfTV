using System.Diagnostics;

namespace MilfTV.Core;

/// <summary>Chronométrage des étapes qui bloquent l'interface : actif seulement dans les scénarios de test
/// (DevScript « perf=1 »), il journalise chaque étape de plus de 15 ms. Sans effet sinon.</summary>
public static class Perf
{
    public static bool Enabled { get; set; }

    public static Scope Measure(string name) => new(Enabled ? name : null);

    /// <summary>Appelle chaque abonné d'un événement et chronomètre ceux qui prennent du temps.</summary>
    public static void Invoke(Action? handlers, string name)
    {
        if (handlers is null) return;
        if (!Enabled) { handlers(); return; }
        foreach (var h in handlers.GetInvocationList().Cast<Action>())
            using (Measure($"{name} → {h.Method.DeclaringType?.Name}.{h.Method.Name}"))
                h();
    }

    public readonly struct Scope : IDisposable
    {
        private readonly string? _name;
        private readonly long _start;

        public Scope(string? name)
        {
            _name = name;
            _start = name is null ? 0 : Stopwatch.GetTimestamp();
        }

        public void Dispose()
        {
            if (_name is null) return;
            var ms = Stopwatch.GetElapsedTime(_start).TotalMilliseconds;
            if (ms >= 15) Log.Info($"Perf {_name} : {ms:0} ms");
        }
    }
}
