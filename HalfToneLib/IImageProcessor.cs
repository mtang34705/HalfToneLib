using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace HalfToneLib
{
    public interface IImageProcessor
    {
        Image<Rgba32> Process(
            Image<Rgba32> source,
            ProcessingOptions options);
    }
}