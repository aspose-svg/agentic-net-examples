// Task: Create a polyline, set points and fill attributes, append to root, and save to a zip archive;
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

    public ZipResourceHandler(string archivePath)
    {
        DisposeArchive();
        _zipStream = new FileStream(archivePath, FileMode.Create);
        _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        _initialized = false;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine the entry name inside the zip
        string zipUri = (_streamsCounter++ == 0)
            ? Path.GetFileName(resource.OriginalUrl.Href)
            : Path.Combine(
                Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                Path.GetFileName(resource.OriginalUrl.Href));

        // Optional prefix for subsequent resources
        string prefix = _initialized ? "my_" : "";
        if (!_initialized) _initialized = true;

        // Create the entry and let Aspose.SVG write the resource into it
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
        // Path to an existing SVG file (used as a base document)
        string inputPath = "input.svg";

        // Path for the resulting ZIP archive
        string zipPath = "output.zip";

        // Load the SVG document
        using (SVGDocument doc = new SVGDocument(inputPath))
        {
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            // Create a <polyline> element
            SVGPolylineElement polyline = (SVGPolylineElement)doc.CreateElementNS(SvgNamespace, "polyline");

            // Set points and visual attributes
            polyline.SetAttribute("points", "50,150 150,50 250,150");
            polyline.SetAttribute("fill", "none");
            polyline.SetAttribute("stroke", "blue");
            polyline.SetAttribute("stroke-width", "2");

            // Append the polyline to the root <svg> element
            doc.RootElement.AppendChild(polyline);

            // Save the document and its resources into a ZIP archive using the custom handler
            using (var handler = new ZipResourceHandler(zipPath))
            {
                doc.Save(handler);
            }
        }

        Console.WriteLine("Saved output.zip");
    }
}
