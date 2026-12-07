// Task: Insert an <image> referencing an local SVG file, set xlink:href, and save to a zip archive;
//       implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with
//       local resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class MyHandler : ResourceHandler, IDisposable
{
    private readonly FileStream _zipStream;
    private readonly ZipArchive _archive;
    private int _streamsCounter;
    private bool _initialized;

    public MyHandler(string zipPath)
    {
        _zipStream = new FileStream(zipPath, FileMode.Create);
        _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        _initialized = false;
        _streamsCounter = 0;
    }

    private string GetEntryName(Resource resource)
    {
        // First resource (the main SVG) gets a simple file name,
        // subsequent resources keep their relative folder structure.
        string originalPath = resource.OriginalUrl.Pathname;
        string entryName = _streamsCounter++ == 0
            ? Path.GetFileName(originalPath)
            : Path.Combine(Path.GetFileName(Path.GetDirectoryName(originalPath)),
                           Path.GetFileName(originalPath));

        string prefix = string.Empty;
        if (_initialized)
            prefix = "my_";
        else
            _initialized = true;

        return prefix + entryName;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        string entryName = GetEntryName(resource);
        using (Stream entryStream = _archive.CreateEntry(entryName).Open())
        {
            resource
                .WithOutputUrl(new Url("file:///" + entryName))
                .Save(entryStream, context);
        }
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Ensure the reference written into the SVG matches the entry name.
        return GetEntryName(resource);
    }

    public void Dispose()
    {
        _archive?.Dispose();
        _zipStream?.Dispose();
    }
}

class Program
{
    static void Main()
    {
        const string sourceSvg = "input.svg";          // base SVG we will edit
        const string referencedSvg = "shapes.svg";     // SVG file referenced by <image>
        const string outputZip = "output.zip";

        // Load the base SVG document
        using (SVGDocument doc = new SVGDocument(sourceSvg))
        {
            // Create an <image> element that references the local SVG file
            SVGImageElement image = (SVGImageElement)doc.CreateElementNS("http://www.w3.org/2000/svg", "image");
            image.SetAttribute("href", referencedSvg); // xlink:href can be set via "href"
            image.SetAttribute("x", "0");
            image.SetAttribute("y", "0");
            image.SetAttribute("width", "300");
            image.SetAttribute("height", "200");

            // Append the image to the root <svg> element
            doc.RootElement.AppendChild(image);

            // Save the document together with its resources into a ZIP archive using the custom handler
            using (var handler = new MyHandler(outputZip))
            {
                doc.Save(handler);
            }
        }

        Console.WriteLine($"Saved {outputZip}");
    }
}
