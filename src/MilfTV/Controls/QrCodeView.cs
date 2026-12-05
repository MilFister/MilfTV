using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using MilfTV.Core;
using Net.Codecrete.QrCodeGenerator;

namespace MilfTV.Controls;

/// <summary>QR code d'un texte (adresse d'un signalement GitHub), en noir sur blanc avec la marge blanche réglementaire
/// (4 modules) : lisible par l'appareil photo d'un téléphone, même sur un écran sombre. Les modules ont une taille entière
/// en pixels de l'interface quand la place le permet, pour des bords nets.</summary>
public sealed class QrCodeView : Control
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<QrCodeView, string?>(nameof(Text));

    private const int QuietZone = 4;
    private QrCode? _code;
    private string? _encoded;

    static QrCodeView() => AffectsRender<QrCodeView>(TextProperty);

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    private QrCode? Code()
    {
        var text = Text;
        if (text == _encoded) return _code;
        _encoded = text;
        _code = null;
        if (string.IsNullOrEmpty(text)) return null;
        try
        {
            // Correction moyenne (15 %) : un reflet sur l'écran ou un léger flou restent lisibles.
            _code = QrCode.EncodeText(text, QrCode.Ecc.Medium);
        }
        catch (DataTooLongException)
        {
            try { _code = QrCode.EncodeText(text, QrCode.Ecc.Low); }
            catch (Exception ex) { Log.Warn("QR code : " + ex.Message); }
        }
        return _code;
    }

    public override void Render(DrawingContext context)
    {
        if (Code() is not { } code) return;
        var count = code.Size + 2 * QuietZone;
        var side = Math.Min(Bounds.Width, Bounds.Height);
        if (side <= 0) return;
        var module = side / count >= 2 ? Math.Floor(side / count) : side / count;
        var total = module * count;
        var x0 = Math.Round((Bounds.Width - total) / 2);
        var y0 = Math.Round((Bounds.Height - total) / 2);
        context.FillRectangle(Brushes.White, new Rect(x0, y0, total, total));
        for (var y = 0; y < code.Size; y++)
        {
            // Modules sombres consécutifs d'une ligne : un seul rectangle (moins d'appels, pas de joints visibles).
            var x = 0;
            while (x < code.Size)
            {
                if (!code.GetModule(x, y)) { x++; continue; }
                var start = x;
                while (x < code.Size && code.GetModule(x, y)) x++;
                context.FillRectangle(Brushes.Black,
                    new Rect(x0 + (start + QuietZone) * module, y0 + (y + QuietZone) * module, (x - start) * module, module));
            }
        }
    }
}
