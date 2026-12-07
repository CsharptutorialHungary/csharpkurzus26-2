using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;

using GPMIDIConvert.Core.FileReader.Interfaces;

namespace GPMIDIConvert.Core.FileReader.GPIF_Extraction;

/// <summary>
/// Maga egy Guitar Pro kotta plain-text XML, de maga a .gp fájl nem XML hanem egy becsomagolt archívum.
/// Ezért szükséges a kicsomagolása. Az archívumban az XML a Content/score.gpif-ben található meg normális esetekben. 
/// GPIFExtractor egyszerűen az aszinkron XML-tartalom kinyeréséért felelős osztály.
/// </summary>
public class GPIFExtractor : IGPIFExtractor
{
    /// <summary>
    /// Aszinkron módon megnyitja a megadott Guitar Pro fájlt ZIP-archívumként, és kiolvassa belőle a <c>Content/score.gpif</c> bejegyzés teljes XML-szövegét.
    /// </summary>
    /// <param name="filePath">A beolvasandó Guitar Pro .gp fájl elérési útja.</param>
    /// <returns>
    /// Egy aszinkron műveletet reprezentáló <see cref="Task{TResult}"/>, amelynek eredménye a kinyert GPIF XML-tartalom egy bazinagy sztringként.
    /// </returns>
    /// <exception cref="InvalidDataException">
    /// Akkor dobódik, ha a fájl sérült, vagy nem érvényes ZIP/Guitar Pro archívum.
    /// </exception>
    /// <exception cref="FileNotFoundException">
    /// Akkor dobódik, ha a <paramref name="filePath"/> helyen nem található fájl, vagy az archívum nem tartalmaz Content/score.gpif-et.
    /// </exception>
    /// <exception cref="IOException">
    /// Akkor dobódik, ha a fájl olvasása közben I/O hiba lép fel, vagy a jogosultság konfliktus van.
    /// </exception>
    public async Task<string> ExtractGpifXmlAsync(string filePath)
    {
        try
        {
            using ZipArchive archive = ZipFile.OpenRead(filePath);
            ZipArchiveEntry? gpifEntry = archive.GetEntry("Content/score.gpif");

            if (gpifEntry is null)
            {
                throw new InvalidDataException("No .gpif file was found.");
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
/*
 * FORRÁSOK:
 * 1. ZipArchive, ZipArchiveEntry, ZIP-el való dolgozás:
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/9-fajl-es-konyvtar-kezeles/tomorites/
 * https://learn.microsoft.com/en-us/dotnet/api/system.io.compression.zipfile?view=net-11.0
 * https://www.youtube.com/watch?v=h_xMqbCCyoc (.NET C#/VB - Zip Files: All You Need to Know)
 * 
 * 2. Stream és StreamReader:
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/9-fajl-es-konyvtar-kezeles/streamek-hasznalata/
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/9-fajl-es-konyvtar-kezeles/szoveges-fajlkezeles-textreader-es-writer-segitsegevel/
 * https://www.youtube.com/watch?v=lZPs5giUzo8 (Reading and Writing to Text Files With StreamReader and StreamWriter in C#)
 * 
 * 3. Aszinkron fájl olvasásnak alapjai:
 * https://csharptutorial.hu/docs/hellovilag-hellocsharp/10-szalkezeles-es-tobbszalu-programozas/aszinkron-programozas-async-await/
 * https://www.youtube.com/watch?v=il9gl8MH17s (C# Async/Await/Task Explained (Deep Dive))
 * */