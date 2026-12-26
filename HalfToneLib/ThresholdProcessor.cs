using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace HalfToneLib
{
    public sealed class ThresholdProcessor : IImageProcessor
    {
        private readonly Rgba32 RGBA32_BLACK = new Rgba32(0, 0, 0);
        private readonly Rgba32 RGBA32_WHITE = new Rgba32(255,255,255);

        public Image<Rgba32> Process(
            Image<Rgba32> source,
            ProcessingOptions options)
        {
            // Implement threshold dithering
            if (source is null) { 
                throw new ArgumentNullException("source");
            }
            
            if(options.Threshold < 0 || options.Threshold > 255)
            {
                throw new ArgumentOutOfRangeException("options");
            }

            var result = new Image<Rgba32>(source.Width, source.Height);
            for(int x = 0; x < source.Width; x++)
            {
                for(int y =0; y < source.Height; y++)
                {
                    var pixel = source[x, y];
                    var luminance = (pixel.R + pixel.G + pixel.B) / 3;

                    if (options.Invert)
                    {
                        result[x, y] = luminance >= options.Threshold ? RGBA32_BLACK : RGBA32_WHITE;
                    }
                    else
                    {
                        result[x, y] = luminance >= options.Threshold ? RGBA32_WHITE : RGBA32_BLACK;
                    }
                    

                }
            }
            return result;
        }
    }
}