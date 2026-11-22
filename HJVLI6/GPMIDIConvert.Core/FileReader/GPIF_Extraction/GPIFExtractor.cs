using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

using GPMIDIConvert.Core.FileReader.Interfaces;

namespace GPMIDIConvert.Core.FileReader.GPIF_Extraction;

public class GPIFExtractor : IGPIFExtractor
{
    public async Task<string> ExtractGpifXmlAsync(string filePath)
    {
        try
        {
            using ZipArchive archive = ZipFile.OpenRead(filePath);
            ZipArchiveEntry? gpifEntry = archive.GetEntry("Content/score.gpif");

            if (gpifEntry is null)
            {
                throw new FileNotFoundException("No .gpif file was found.");
            }

            using Stream entryStream = gpifEntry.Open();
            using StreamReader reader = new StreamReader(entryStream);
            return await reader.ReadToEndAsync();
        }
        catch (InvalidDataException e)
        {
            throw new InvalidDataException($"The file '{Path.GetFileName(filePath)}' has gone bad.");
        }
        catch (FileNotFoundException e)
        {
            throw new FileNotFoundException("The file was not found at the given path.", e);
        }
        catch (UnauthorizedAccessException e)
        {
            throw new IOException($"Access was denied when attempting to read '{filePath}'.", e);
        }
        catch (IOException e)
        {
            throw new IOException($"Failed to read the Guitar Pro file '{Path.GetFileName(filePath)}'. Find out why!", e);
        }
    }
}
