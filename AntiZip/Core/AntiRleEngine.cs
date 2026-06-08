using System.IO;
using System.Text;
using AntiZip.Shared;

namespace AntiZip.Core;

public class AntiRleEngine : IAntiCompressionAlgorithm
{
    private const byte AlgorithmId = 1;

    private IEnumerable<(byte Value, int Count)> EnumerableRuns(Stream stream)
    {
        int currentByte = stream.ReadByte();
        if (currentByte == -1)
        {
            yield break;
        }

        int runLength = 1;

        while (true)
        {
            int nextByte = stream.ReadByte();

            if (nextByte == currentByte)
            {
                runLength++;
            }
            else
            {
                yield return ((byte)currentByte, runLength);

                if (nextByte == -1)
                {
                    yield break;
                }
                
                currentByte = nextByte;
                runLength = 1;
            }
        }
    }

    public void Inflate(Stream input, Stream output, int multiplier)
    {
        if (multiplier <= 1)
        {
            throw new ArgumentException("multiplier must be greater than 1");
        }
        
        var bufferedInput = new BufferedStream(input);
        var bufferedOutput = new BufferedStream(output);
        
        using (var writer = new BinaryWriter(bufferedOutput, Encoding.UTF8, leaveOpen: true))
        {
            writer.Write(Constants.Signature);
            writer.Write(AlgorithmId);
            writer.Write(multiplier);
            writer.Flush();
        }

        foreach (var run in EnumerableRuns(bufferedInput))
        {
            int outputCount = run.Count > 1 ? run.Count * multiplier : 1;

            for (int i = 0; i < outputCount; i++)
            {
                bufferedOutput.WriteByte(run.Value);
            }
        }
        
        bufferedOutput.Flush();
    }

    public void Deflate(Stream input, Stream output)
    {
        var bufferedInput = new BufferedStream(input);
        var bufferedOutput = new BufferedStream(output);
        
        using var reader = new BinaryReader(bufferedInput, Encoding.UTF8, leaveOpen: true);
        
        byte[] fileSignature = reader.ReadBytes(Constants.Signature.Length);
        if (!fileSignature.SequenceEqual(Constants.Signature))
        {
            throw new InvalidDataException("Bad file signature");
        }
        
        byte algorithmId = reader.ReadByte();
        if (algorithmId != AlgorithmId)
        {
            throw new InvalidDataException("Bad algorithm id");
        }
        
        int multiplier = reader.ReadInt32();
        if (multiplier <= 1)
        {
            throw new InvalidDataException("Bad multiplier");
        }

        foreach (var run in EnumerableRuns(bufferedInput))
        {
            int originalCount = 1;

            if (run.Count > 1)
            {
                if (run.Count % multiplier != 0)
                {
                    throw new InvalidDataException("Bad multiplier");
                }
                
                originalCount = run.Count / multiplier;
            }

            for (int i = 0; i < originalCount; i++)
            {
                bufferedOutput.WriteByte(run.Value);
            }
        }
        
        bufferedOutput.Flush();
    }
}