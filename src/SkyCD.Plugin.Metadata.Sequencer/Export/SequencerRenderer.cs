using System.Globalization;
using SkiaSharp;
using SkyCD.Plugin.Metadata.Sequencer.Models;

namespace SkyCD.Plugin.Metadata.Sequencer.Export;

internal static class SequencerRenderer
{
    internal static byte[]? Render(SequencerFacts facts, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        using var surface = SKSurface.Create(new SKImageInfo(512, 384));
        if (surface is null)
            return null;
        var canvas = surface.Canvas;
        canvas.Clear(SKColor.Parse("#F5F7FB"));
        using var font = new SKFont(SKTypeface.Default, 14);
        using var paint = new SKPaint { IsAntialias = true };
        string? Value(string key) => facts.Values.GetValueOrDefault(key) switch
        {
            string text => text,
            long integer => integer.ToString(CultureInfo.InvariantCulture),
            double number => number.ToString("0.##", CultureInfo.InvariantCulture),
            bool boolean => boolean.ToString(),
            _ => null
        };
        var application = Value("Application") ?? Value("Tracker") ?? Value("Format");
        var title = Value("Title") ?? application ?? "Sequencer";
        DrawText(title, 20, 31, 22);
        DrawText(string.Join("  ", new[] { application, Value("ApplicationVersion") }.Where(value => value is not null)), 20, 53, 13);

        var y = 80f;
        foreach (var value in facts.Values.Where(value => value.Key is not ("Kind" or "Format" or "Title" or "Application"
                     or "ApplicationVersion" or "Tracker")))
        {
            token.ThrowIfCancellationRequested();
            var label = value.Key switch
            {
                "DeclaredTrackCount" => "Declared tracks",
                "InstrumentNames" => "Instruments",
                _ => value.Key
            };
            DrawText(label, 20 + (y >= 240 ? 236 : 0), y >= 240 ? y - 160 : y, 13, 104);
            DrawText(Value(value.Key) ?? "", 134 + (y >= 240 ? 236 : 0), y >= 240 ? y - 160 : y, 13, 112);
            y += 20;
            if (y >= 400)
                break;
        }
        var index = 0;
        foreach (var name in facts.Names.Take(30))
        {
            token.ThrowIfCancellationRequested();
            DrawText(name, 20 + index % 3 * 158, 248 + index / 3 * 13, 11, 148);
            index++;
        }

        token.ThrowIfCancellationRequested();
        using var image = surface.Snapshot();
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        return encoded?.ToArray();

        void DrawText(string text, float x, float baseline, float size, float width = 472)
        {
            font.Size = size;
            paint.Color = SKColor.Parse("#202E44");
            var length = font.BreakText(text, width);
            canvas.DrawText(text[..(int)Math.Min(length, text.Length)], x, baseline, SKTextAlign.Left, font, paint);
        }
    }
}
