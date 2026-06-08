using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AntiZip.Core;

namespace AntiZip.Tests;

[TestClass]
public sealed class AntiRleEngineTests
{
    [TestMethod]
    public void InflateAndDeflate_ShouldRestoreOriginalDataPerfectly()
    {
        var engine = new AntiRleEngine();

        string originalText = "Whaaat??";
        byte[] originalBytes = Encoding.UTF8.GetBytes(originalText);

        const int multiplier = 3;
        
        using var originalStream = new MemoryStream(originalBytes);
        using var inflatedStream = new MemoryStream();
        using var deflatedStream = new MemoryStream();
        
        engine.Inflate(originalStream, inflatedStream, multiplier);
        
        inflatedStream.Position = 0;
        
        engine.Deflate(inflatedStream, deflatedStream);
        
        byte[] restoredBytes = deflatedStream.ToArray();
        string restoredText = Encoding.UTF8.GetString(restoredBytes);
        
        CollectionAssert.AreEqual(originalBytes, restoredBytes, "Не збігається нічого!");
        
        Assert.AreEqual(originalText, restoredText, "Не збігається нічого в тексті!");
    }
}