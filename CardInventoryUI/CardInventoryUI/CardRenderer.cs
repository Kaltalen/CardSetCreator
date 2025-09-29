using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Maui.Graphics;
using MtgApiManager.Lib.Model;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using Svg.Skia;
using static System.Net.Mime.MediaTypeNames;

namespace CardInventoryUI
{


    public class CardRenderer
    {
        public void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e, Card card)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear(SKColors.Black);

            try
            {
                int width = e.Info.Width;
                int height = e.Info.Height;
                //double scale = 0.155;
                //h = 4,052
                //w = 2,903
                var baseHeight = 4052;
                var baseWidth = 2903;
                double scale = Math.Min((double)width / baseWidth, (double)height / baseHeight);

                if (card == null)
                {
                    using var paint = new SKPaint
                    {
                        Color = SKColors.Gray,
                        TextSize = (int)(240 * scale),
                        IsAntialias = true
                    };
                    canvas.DrawText("No card loaded", 40, 100, paint);
                    return;
                }
                System.Diagnostics.Debug.WriteLine($"Rendering Card: {card?.Name}");

                
                

                // Helper for safe image drawing

                card.CalcCard();

                string bgPath = GetBgPath(card);
                string boxesPath = GetBoxesPath(card);
                string framePath = GetFramePath(card);
                //string manaPath = GetManaPath(card);
                string ptPath = GetPTPath(card);

                DrawImageIfExists(e, $"C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\img\\{bgPath}", 0, -0.01, scale, scale);
                DrawImageIfExists(e, $"C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\img\\{boxesPath}", 0, -0.26, scale, scale);
                DrawImageIfExists(e, $"C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\img\\{framePath}", 0, 0, scale, scale);
                //DrawImageIfExists(e, $"C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\img\\{manaPath}", 0, 0, scale, scale);
                //DrawImageIfExists(_card.ArtFile, new SKRect(40, 80, width - 40, height / 2));
                //DrawImageIfExists(_card.SetSymbolFile, new SKRect(width - 100, height / 2 + 40, width - 40, height / 2 + 100));

                //PrivateFontCollection collection = new PrivateFontCollection();
                //collection.AddFontFile(@"C:\Projects\MyProj\free3of9.ttf");
                //FontFamily fontFamily = new FontFamily("Free 3 of 9", collection);
                //Font font = new Font(fontFamily, height);
                SKTypeface titleFont = SKTypeface.FromFile("C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\fonts\\beleren-bold_P1.01.ttf");
                SKTypeface bodyFont = SKTypeface.FromFile("C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\fonts\\mplantin.ttf");

                using var paintText = new SKPaint
                {
                    Color = SKColors.Black,
                    IsAntialias = true,
                    Typeface = titleFont,//SKTypeface.FromFamilyName("Arial"),
                    TextSize = (int)(150 * scale)
                };

                canvas.DrawText(card.Name ?? "", width / 2 - (int)(1260 * scale), height / 2 - (int)(1670 * scale), paintText);

                paintText.TextSize = (int)(125 * scale);
                canvas.DrawText(card.Type ?? "", width / 2 - (int)(1260 * scale), height / 2 + (int)(500 * scale), paintText);

                if(!string.IsNullOrEmpty(card.PT) && card.PT != "—")
                {
                    DrawImageIfExists(e, $"C:\\Users\\Talen\\Repos\\CardSetCreator\\CardInventoryUI\\CardInventoryUI\\assets\\img\\{ptPath}", 2, 6.3, scale, scale);
                    paintText.TextSize = (int)(150 * scale);
                    canvas.DrawText(card.PT, width / 2 + (int)(1010 * scale), height / 2 + (int)(1860 * scale), paintText);
                }
                

                paintText.TextSize = (int)(112 * scale);
                paintText.Typeface = bodyFont;

                var textArea = new SKRect(width / 2 - (int)(1280 * scale), height / 2 + (int)(620 * scale), width / 2 + (int)(1280 * scale), height / 2 + (int)(1820 * scale));
                DrawWrappedText(canvas, card.OracleText ?? card.Notes, paintText, textArea);

                //float y = height / 2 + (int)(760 * scale);
                //if (!string.IsNullOrEmpty(card.OracleText))
                //{
                //    foreach (var line in card.OracleText.Split('\n'))
                //    {
                //        if(!string.IsNullOrEmpty(line))
                //        {
                //            canvas.DrawText(line, width / 2 - (int)(1260 * scale), y, paintText);
                //        }
                //        y += (int)(200 * scale);
                //    }
                //}

                string cardName = card.Name;
                string manaCost = card.ManaCost;

                float xPosition = width / 2 + (int)(1260 * scale);
                float yBaseline = height / 2 - (int)(1670 * scale);
                string _manaFolder = $"C:/Users/Talen/Repos/CardSetCreator/CardInventoryUI/CardInventoryUI/assets/img/symbols/";
                // Draw mana icons on the right, returns leftmost X after icons
                float rightBoundaryAfterIcons = DrawManaRightToLeft(
                    canvas,
                    manaCost,
                    _manaFolder,
                    xPosition,
                    yBaseline,
                    scale
                );

                float availableWidthForName = rightBoundaryAfterIcons - xPosition;

                // Draw the name, truncating if necessary (use your existing name-draw logic)
                //using var paint2 = new SKPaint { IsAntialias = true, TextSize = 32, Color = SKColors.Black, Typeface = SKTypeface.FromFamilyName("Beleren", SKFontStyle.Bold) };
                //string drawName = cardName;
                //var measure = paint2.MeasureText(drawName);
                //if (measure > availableWidthForName)
                //{
                //    while (drawName.Length > 0 && paint2.MeasureText(drawName + "…") > availableWidthForName)
                //        drawName = drawName.Substring(0, drawName.Length - 1);
                //    drawName += "…";
                //}
                //canvas.DrawText(drawName, margin, yBaseline, paint2);

            }
            catch (Exception ex)
            {
                using var errorPaint = new SKPaint
                {
                    Color = SKColors.Red,
                    TextSize = 12,
                    IsAntialias = true
                };
                canvas.DrawText("Error: " + ex.Message, 10, 20, errorPaint);
                float y = 40;
                if (!string.IsNullOrEmpty(ex.StackTrace))
                {
                    foreach (var line in ex.StackTrace.Split('\n'))
                    {
                        canvas.DrawText(line, 10, y, errorPaint);
                        y += (int)(10);
                    }
                }
                System.Diagnostics.Debug.WriteLine("PaintSurface Exception: " + ex);
            }
        }
        private void DrawImageIfExists(SKPaintSurfaceEventArgs e, string? path, double percentOffsetX, double percentOffsetY, double xScale, double yScale)
        {
            var canvas = e.Surface.Canvas;

            if (string.IsNullOrWhiteSpace(path)) return;
            if (!File.Exists(path)) return;


            using var bitmap = SKBitmap.Decode(path);

            int canvasWidth = e.Info.Width;
            int canvasHeight = e.Info.Height;
            int scaledImageWidth = (int)(bitmap.Width * xScale);
            int scaledImageHeight = (int)(bitmap.Height * yScale);
            int xCenteringOffset = (canvasWidth - scaledImageWidth) / 2;
            int yCenteringOffset = (canvasHeight - scaledImageHeight) / 2;
            int xOffset = xCenteringOffset + (int)(percentOffsetX * scaledImageWidth);
            int yOffset = yCenteringOffset + (int)(percentOffsetY * scaledImageHeight);


            SKRect rect = new SKRect(xOffset, yOffset, xOffset + scaledImageWidth, yOffset + scaledImageHeight);



            if (bitmap != null)
                canvas.DrawBitmap(bitmap, rect);
        }

        string GetFramePath(Card card)
        {
            if (card.Type.Contains("Artifact"))
                return "frames/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "frames/Colourless.png";
            if (card.Colors.Length > 1)
                return "frames/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "frames/W.png",
                "U" => "frames/U.png",
                "B" => "frames/B.png",
                "R" => "frames/R.png",
                "G" => "frames/G.png",
                _ => "frames/Colourless.png"
            };
        }
        string GetPTPath(Card card)
        {
            if (card.Type.Contains("Artifact"))
                return "pt_boxes/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "pt_boxes/Colourless.png";
            if (card.Colors.Length > 1)
                return "pt_boxes/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "pt_boxes/W.png",
                "U" => "pt_boxes/U.png",
                "B" => "pt_boxes/B.png",
                "R" => "pt_boxes/R.png",
                "G" => "pt_boxes/G.png",
                _ => "pt_boxes/Colourless.png"
            };
        }
        string GetBoxesPath(Card card)
        {
            if (card.Type.Contains("Artifact"))
                return "boxes/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "boxes/Colourless.png";
            if (card.Colors.Length > 1)
                return "boxes/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "boxes/W.png",
                "U" => "boxes/U.png",
                "B" => "boxes/B.png",
                "R" => "boxes/R.png",
                "G" => "boxes/G.png",
                _ => "boxes/Colourless.png"
            };
        }
        string GetBgPath(Card card)
        {
            if (card.Type.Contains("Artifact"))
                return "bg/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "bg/Colourless.png";
            if (card.Colors.Length > 1)
                return "bg/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "bg/W.png",
                "U" => "bg/U.png",
                "B" => "bg/B.png",
                "R" => "bg/R.png",
                "G" => "bg/G.png",
                _ => "bg/Colourless.png"
            };
        }

        // sizes (adjust to match your layout)
        public float ManaIconSize { get; set; } = 170f;
        public float ManaIconPadding { get; set; } = 26f;

        // caches
        private readonly Dictionary<string, SKBitmap> _pngCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, SKSvg> _svgCache = new(StringComparer.OrdinalIgnoreCase);

        // Regex to parse {X} tokens
        private static readonly Regex ManaTokenRegex = new(@"\{(.*?)\}", RegexOptions.Compiled);

        // Normalize symbol to file name (basic)
        // Examples:
        //  "R" => "r"
        //  "W/U" => "wu"
        //  "2" => "2"
        //  "P" phyrexian? -> "p" (you may want to refine)
        private static string NormalizeManaSymbol(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw ?? "";

            // some tokens have stuff like "W/U" or "WP" or "2"
            var s = raw.Trim().ToLowerInvariant();

            // Common formatting: remove braces already removed, remove slashes
            s = s.Replace("/", "");

            // Replace special characters if any (∞ etc.)
            s = s.Replace("∞", "infinity");

            // Phyrexian style might be "w/p" or "wp" depending on source - keep as-is
            // If you want map entries, you can add them here.

            return s;
        }

        // Given a token (inside braces) return candidate file paths in prefer-order (png first)
        // baseFolder should be the path to your mana folder (absolute or relative to app working dir)
        private IEnumerable<string> GetCandidatePaths(string token, string baseFolder)
        {
            var norm = NormalizeManaSymbol(token);
            if (string.IsNullOrEmpty(norm)) yield break;

            // Prefer PNG (faster). Then SVG
            yield return Path.Combine(baseFolder, norm + ".png");
            yield return Path.Combine(baseFolder, norm + ".svg");

            // Additional fallbacks (e.g. multiple naming conventions)
            // e.g. some repos use names like "w_u" or "wu" or "white_blue".
            // Add additional heuristics as needed:
            yield return Path.Combine(baseFolder, norm.Replace(" ", "_") + ".png");
            yield return Path.Combine(baseFolder, norm.Replace(" ", "_") + ".svg");
        }

        // Parse mana cost string like "{2}{R}{W}" -> ["2","R","W"]
        public static List<string> ParseManaCost(string manaCost)
        {
            if (string.IsNullOrWhiteSpace(manaCost)) return new List<string>();
            var m = ManaTokenRegex.Matches(manaCost);
            var list = new List<string>(m.Count);
            foreach (Match match in m)
            {
                if (match.Groups.Count > 1)
                    list.Add(match.Groups[1].Value);
            }
            return list;
        }

        // Load PNG (cached). Returns null if not found or load failed.
        private SKBitmap LoadPng(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (_pngCache.TryGetValue(path, out var cached)) return cached;
            try
            {
                if (!File.Exists(path)) return null;
                using var stream = File.OpenRead(path);
                var bmp = SKBitmap.Decode(stream);
                if (bmp != null)
                {
                    _pngCache[path] = bmp;
                    return bmp;
                }
            }
            catch
            {
                // ignore and return null
            }
            return null;
        }

        // Load SVG (cached). Returns SKSvg instance or null.
        private SKSvg LoadSvg(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (_svgCache.TryGetValue(path, out var cached)) return cached;
            try
            {
                if (!File.Exists(path)) return null;

                // Use SKSvg's CreateFromFile or CreateFromStream factory (CreateFromFile builds the picture).
                // CreateFromFile returns SKSvg instance with Picture property populated.
                var svg = SKSvg.CreateFromFile(path);
                if (svg != null && svg.Picture != null)
                {
                    _svgCache[path] = svg;
                    return svg;
                }
            }
            catch
            {
                // ignore and return null
            }
            return null;
        }

        // Attempt to get a path for the symbol in the baseFolder; will return the first existing path or null
        private string ResolveExistingManaPath(string token, string baseFolder)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(baseFolder)) return null;
            foreach (var candidate in GetCandidatePaths(token, baseFolder))
            {
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        // Draw a single icon into rect. Returns true if drawn.
        private bool DrawIconIntoRect(SKCanvas canvas, string assetPath, SKRect rect)
        {
            if (string.IsNullOrEmpty(assetPath)) return false;

            if (assetPath.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            {
                var bmp = LoadPng(assetPath);
                if (bmp == null) return false;
                // Draw bitmap scaled to fit rect
                canvas.DrawBitmap(bmp, rect);
                return true;
            }
            else if (assetPath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                var svg = LoadSvg(assetPath);
                if (svg == null || svg.Picture == null) return false;

                var pic = svg.Picture;
                var bounds = pic.CullRect;

                if (bounds.Width <= 0 || bounds.Height <= 0)
                {
                    // nothing sensible to scale
                    return false;
                }

                // compute scale to fit rect while preserving aspect ratio
                float scaleX = rect.Width / bounds.Width;
                float scaleY = rect.Height / bounds.Height;
                float scale = Math.Min(scaleX, scaleY);

                // center the scaled picture inside rect
                float scaledWidth = bounds.Width * scale;
                float scaledHeight = bounds.Height * scale;

                float tx = rect.Left - bounds.Left * scale + (rect.Width - scaledWidth) / 2f;
                float ty = rect.Top - bounds.Top * scale + (rect.Height - scaledHeight) / 2f;

                canvas.Save();
                canvas.Translate(tx, ty);
                canvas.Scale(scale, scale);
                canvas.DrawPicture(pic);
                canvas.Restore();

                return true;
            }

            return false;
        }

        /// <summary>
        /// Draw mana icons from manaCost right-to-left inside the given bounding area.
        /// Returns the X coordinate of the leftmost pixel *after* the last icon was drawn.
        /// If nothing was drawn returns (xLeft + width).
        /// </summary>
        /// <param name="canvas">SKCanvas</param>
        /// <param name="manaCost">e.g. "{2}{R}{W}"</param>
        /// <param name="baseFolder">folder where mana assets live (png/svg)</param>
        /// <param name="xLeft">left X of the name area</param>
        /// <param name="yBaseline">baseline Y where icons should align</param>
        /// <param name="width">total width available for name+icons region</param>
        /// <returns>X coordinate (float) that can be used as the right boundary for the name text (i.e. availableWidth = returnedX - xLeft)</returns>
        public float DrawManaRightToLeft(SKCanvas canvas, string manaCost, string baseFolder, float xRight, float yBaseline, double scale)
        {
            float rightX = xRight;
            if (canvas == null) return rightX;
            if (string.IsNullOrEmpty(manaCost) || string.IsNullOrEmpty(baseFolder)) return rightX;

            var tokens = ParseManaCost(manaCost);
            if (tokens == null || tokens.Count == 0) return rightX;

            float iconSize = (float) (ManaIconSize * scale);
            float pad = (float)(ManaIconPadding * scale);

            // draw reversed
            foreach (var token in tokens.AsEnumerable().Reverse())
            {
                var path = ResolveExistingManaPath(token, baseFolder);
                if (path == null)
                {
                    // nothing for this token; still reserve space? You may choose to skip reservation.
                    // We'll skip reserving space if there's no asset.
                    continue;
                }

               


                // 2. Create an SKPaint object to define the style and color of the circle.
                var paint = new SKPaint();
                paint.Style = SKPaintStyle.StrokeAndFill; // Or SKPaintStyle.StrokeAndFill for a filled circle
                paint.Color = SKColors.Black;
                paint.StrokeWidth = 0;

                // Draw shadow first
                canvas.DrawCircle(rightX - (iconSize * 0.55f), yBaseline - (iconSize * 0.25f), (iconSize/2), paint);


                var rect = new SKRect(rightX - iconSize, yBaseline - iconSize * 0.8f, rightX, yBaseline + iconSize * 0.2f);

                // draw but ignore success - if fails, skip
                DrawIconIntoRect(canvas, path, rect);


                rightX -= (iconSize + pad);
            }

            return rightX; // leftmost X after icons drawn
        }
        public void DrawWrappedText(SKCanvas canvas, string text, SKPaint paint, SKRect area, float lineSpacing = 1.2f, float minFontSize = 12f)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            float originalSize = paint.TextSize;

            // Keep shrinking until the text fits or hits minFontSize
            while (paint.TextSize >= minFontSize)
            {
                if (TryDrawWrappedText(canvas, text, paint, area, lineSpacing, simulate: false))
                    return;

                paint.TextSize -= 1f;
            }

            // If still too big, just draw truncated text
            paint.TextSize = minFontSize;
            TryDrawWrappedText(canvas, text, paint, area, lineSpacing, simulate: false, truncate: true);

            // Restore paint size (in case reused later)
            paint.TextSize = originalSize;
        }

        private bool TryDrawWrappedText(SKCanvas canvas, string text, SKPaint paint, SKRect area, float lineSpacing, bool simulate, bool truncate = false)
        {
            float lineHeight = paint.TextSize * lineSpacing;
            float x = area.Left;
            float y = area.Top + paint.TextSize;

            var paragraphs = text.Split('\n');

            foreach (var para in paragraphs)
            {
                var words = para.Split(' ');
                var line = "";

                foreach (var word in words)
                {
                    var testLine = string.IsNullOrEmpty(line) ? word : line + " " + word;
                    float testWidth = paint.MeasureText(testLine);

                    if (testWidth > area.Width)
                    {
                        if (!simulate)
                            canvas.DrawText(line, x, y, paint);

                        line = word;
                        y += lineHeight;

                        if (y > area.Bottom)
                            return truncate; // if truncating, accept overflow
                        if (simulate) return false;
                    }
                    else
                    {
                        line = testLine;
                    }
                }

                if (!string.IsNullOrEmpty(line))
                {
                    if (!simulate)
                        canvas.DrawText(line, x, y, paint);

                    y += lineHeight;
                    if (y > area.Bottom)
                        return truncate;
                }

                // small gap between abilities
                y += lineHeight * 0.2f;
            }

            return true;
        }
        public void Dispose()
        {
            // dispose bitmaps
            foreach (var kv in _pngCache)
            {
                kv.Value.Dispose();
            }
            _pngCache.Clear();

            // dispose SVGs
            foreach (var kv in _svgCache)
            {
                try { kv.Value.Dispose(); } catch { /* swallow */ }
            }
            _svgCache.Clear();
        }
    }
}

