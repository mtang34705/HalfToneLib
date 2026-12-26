using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace HalfToneLib.Tests
{
    public class ThresholdProcessorTests
    {
        [Fact]
        public void ShouldThrowWhenSourceIsNull()
        {
            var sut = new ThresholdProcessor();
            Image<Rgba32> image = null;
            ProcessingOptions options = null;

            var exception = Assert.Throws<ArgumentNullException>(() => sut.Process(image, options));

            Assert.Equal("source", exception.ParamName);
        }

        [Fact]
        public void ShouldThrowWhenThreshouldInvalid()
        {
            var sut = new ThresholdProcessor();
            Image<Rgba32> image = new Image<Rgba32>(1,1);
            ProcessingOptions options = new ProcessingOptions { Threshold = -1};
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() => sut.Process(image, options));

            Assert.Equal("options",  exception.ParamName);
        }

        [Fact]
        public void ShouldSetPixelValuesAccordingToThreshold()
        {
            var sut = new ThresholdProcessor();
            Image<Rgba32> image = new Image<Rgba32>(2, 2);
            image[0, 0] = new Rgba32(0, 0, 0);
            image[0, 1] = new Rgba32(126, 126, 126);
            image[1, 0] = new Rgba32(129, 129, 129);
            image[1, 1] = new Rgba32(255, 255, 255);
            ProcessingOptions options = new ProcessingOptions { Threshold = 128 };

            var result = sut.Process(image, options);

            Assert.Equal(new Rgba32(0,0,0), result[0,0]);
            Assert.Equal(new Rgba32(0, 0, 0), result[0, 1]);
            Assert.Equal(new Rgba32(255,255,255), result[1, 0]);
            Assert.Equal(new Rgba32(255, 255, 255), result[1, 1]);
        }

        [Fact]
        public void ShouldRespectInvertOption()
        {
            var sut = new ThresholdProcessor();
            Image<Rgba32> image = new Image<Rgba32>(2, 2);
            image[0, 0] = new Rgba32(0, 0, 0);
            image[0, 1] = new Rgba32(126, 126, 126);
            image[1, 0] = new Rgba32(129, 129, 129);
            image[1, 1] = new Rgba32(255, 255, 255);
            ProcessingOptions options = new ProcessingOptions { Threshold = 128 , Invert= true};

            var result = sut.Process(image, options);

            Assert.Equal(new Rgba32(255, 255, 255), result[0, 0]);
            Assert.Equal(new Rgba32(255, 255, 255), result[0, 1]);
            Assert.Equal(new Rgba32(0, 0, 0), result[1, 0]);
            Assert.Equal(new Rgba32(0, 0, 0), result[1, 1]);
        }
    }
}
