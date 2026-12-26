namespace HalfToneLib
{
    public sealed record ProcessingOptions(
        int Threshold = 128,
        bool Invert = false
    );
}