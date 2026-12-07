// Task: Use a custom ResourceHandler to embed local CSS files when saving the SVG to a zip archive;
//       implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with
//       local resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class ZipResourceHandler : ResourceHandler, IDisposable
{
    private FileStream _zipStream;
    private ZipArchive _archive;
    private int _streamsCounter;
    private bool _initialized;

    public ZipResourceHandler(string zipPath)
    {
        DisposeArchive();
        _zipStream = new FileStream(zipPath, FileMode.Create);
        _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        _initialized = false;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine the entry name inside the zip.
        string zipUri = (_streamsCounter++ == 0)
            ? Path.GetFileName(resource.OriginalUrl.Href)
            : Path.Combine(
                Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                Path.GetFileName(resource.OriginalUrl.Href));

        // Optional prefix for subsequent resources.
        string prefix = _initialized ? "my_" : "";
        if (!_initialized) _initialized = true;

        // Create the entry and write the resource into it.
        using (Stream entryStream = _archive.CreateEntry(prefix + zipUri).Open())
        {
            resource
                .WithOutputUrl(new Url("file:///" + prefix + zipUri))
                .Save(entryStream, context);
        }
    }

    private void DisposeArchive()
    {
        _archive?.Dispose();
        _archive = null;

        _zipStream?.Dispose();
        _zipStream = null;

        _streamsCounter = 0;
    }

    public void Dispose()
    {
        DisposeArchive();
    }
}

class Program
{
    static void Main()
    {
        // Path to the source SVG that may reference external CSS files.
        string inputPath = "input.svg";

        // Path for the resulting ZIP archive containing the SVG and its resources.
        string outputZip = "output.zip";

        // Load the SVG document.
        using (SVGDocument doc = new SVGDocument(inputPath))
        {
            // Save the document together with its resources into the ZIP archive.
            using (var handler = new ZipResourceHandler(outputZip))
            {
                doc.Save(handler);
            }
        }

        Console.WriteLine("Saved output.zip");
    }
}
