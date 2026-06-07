using System.IO;

namespace AntiZip.Core;

public interface IAntiCompressionAlgorithm
{
    void Inflate(Stream input, Stream output, int multiplier);
    void Deflate(Stream input, Stream output);
}