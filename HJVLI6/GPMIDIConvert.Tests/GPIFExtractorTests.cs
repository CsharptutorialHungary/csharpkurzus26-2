using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

using GPMIDIConvert.Core.FileReader.GPIF_Extraction;

namespace GPMIDIConvert.Tests;

public class GPIFExtractorTests
{
    [Test]
    public void ExtractGpifXmlAsync_ArchiveMissingScoreGpif_ThrowsInvalidDataException()
    {
        string tempZip = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.gp");
        try
        {
            using (var archive = ZipFile.Open(tempZip, ZipArchiveMode.Create))
            {
                archive.CreateEntry("Content/something.xml");
            }

            var extractor = new GPIFExtractor();
            Assert.ThrowsAsync<InvalidDataException>(async () => await extractor.ExtractGpifXmlAsync(tempZip));
        }
        finally
        {
            if (File.Exists(tempZip))
            {
                File.Delete(tempZip);
            }
        }
    }
}
