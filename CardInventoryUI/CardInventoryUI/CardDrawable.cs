
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Platform;
using IImage = Microsoft.Maui.Graphics.IImage;

namespace CardInventoryUI
{

    public class CardDrawable : IDrawable
    {
        public string? ArtUrl { get; set; }
        public string? FrameUrl { get; set; }
        public string? SetSymbolUrl { get; set; }
        public Card? Card { get; set; }

        private IImage? _artImage;
        private IImage? _frameImage;
        private IImage? _setSymbolImage;

        public async Task LoadAssetsAsync()
        {
            var http = new HttpClient();

            if (!string.IsNullOrEmpty(ArtUrl))
            {
                var artStream = await http.GetStreamAsync(ArtUrl);
                _artImage = PlatformImage.FromStream(artStream);
            }

            if (!string.IsNullOrEmpty(FrameUrl))
            {
                var frameStream = await http.GetStreamAsync(FrameUrl);
                _frameImage = PlatformImage.FromStream(frameStream);
            }

            if (!string.IsNullOrEmpty(SetSymbolUrl))
            {
                var setStream = await http.GetStreamAsync(SetSymbolUrl);
                _setSymbolImage = PlatformImage.FromStream(setStream);
            }
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(dirtyRect);

            // Draw art
            if (_artImage != null)
            {
                canvas.DrawImage(_artImage, 20, 60, 410, 300);
            }

            // Draw frame overlay
            if (_frameImage != null)
            {
                canvas.DrawImage(_frameImage, 0, 0, 450, 600);
            }

            // Draw set symbol
            if (_setSymbolImage != null)
            {
                canvas.DrawImage(_setSymbolImage, 350, 370, 40, 40);
            }

            // Draw card name
            if (Card != null)
            {
                canvas.FontColor = Colors.Black;
                canvas.FontSize = 18;
                canvas.DrawString(Card.Name, 20, 20, 410, 30,
                    HorizontalAlignment.Left, VerticalAlignment.Top);

                canvas.FontSize = 16;
                canvas.DrawString(Card.TypeLine, 20, 370, 300, 30,
                    HorizontalAlignment.Left, VerticalAlignment.Top);

                canvas.FontSize = 14;
                canvas.DrawString(Card.OracleText, 20, 420, 410, 160,
                    HorizontalAlignment.Left, VerticalAlignment.Top);
            }
        }
    }
}
