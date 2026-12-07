// Task: Load an SVG from a stream, edit root attributes, and save the modified document into archive.zip.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        const string inputFile = "input.svg";
        const string zipPath = "archive.zip";
        const string tempSvg = "temp_modified.svg";

        // Load the SVG document from a file stream
        using (FileStream stream = new FileStream(inputFile, FileMode.Open, FileAccess.Read))
        using (SVGDocument doc = new SVGDocument(stream, "."))
        {
            // Edit attributes of the root <svg> element
            var root = doc.RootElement;
            root.SetAttribute("width", "500");
            root.SetAttribute("height", "400");
            root.SetAttribute("data-modified", "true");

            // Save the modified SVG to a temporary file
            doc.Save(tempSvg);
        }

        // Create a ZIP archive containing the modified SVG
        using (var archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
        {
            archive.CreateEntryFromFile(tempSvg, Path.GetFileName(inputFile));
        }

        // Clean up the temporary file
        if (File.Exists(tempSvg))
            File.Delete(tempSvg);

        Console.WriteLine($"Saved {zipPath}");
    }
}
