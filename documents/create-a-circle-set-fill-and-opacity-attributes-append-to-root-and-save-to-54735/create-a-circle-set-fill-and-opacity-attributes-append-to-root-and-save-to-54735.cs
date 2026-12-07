// Task: Create a circle, set fill and opacity attributes, append to root, and save to a zip archive;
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
        _zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite);
        _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        _initialized = false;
        _streamsCounter = 0;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        string entryName = (_streamsCounter++ == 0)
            ? "document.svg"
            : Path.GetFileName(resource.OriginalUrl.Href);

        string prefix = String.Empty;
        if (_initialized)
            prefix = "my_";
        else
            _initialized = true;

        using (Stream entryStream = _archive.CreateEntry(prefix + entryName).Open())
        {
            // Save the resource into the zip entry using a matching output URL.
            resource.WithOutputUrl(new Url("file:///" + prefix + entryName)).Save(entryStream, context);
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
        const string SvgNamespace = "http://www.w3.org/2000/svg";
        const string tempSvgPath = "temp.svg";
        const string zipPath = "output.zip";

        // -----------------------------------------------------------------
        // 1. Build a simple SVG document with a circle.
        // -----------------------------------------------------------------
        using (var doc = new SVGDocument())
        {
            var svgRoot = doc.RootElement;

            var circle = (SVGCircleElement)doc.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 100;
            circle.Cy.BaseVal.Value = 100;
            circle.R.BaseVal.Value = 50;
            circle.SetAttribute("fill", "red");
            circle.SetAttribute("opacity", "0.5");   // overall opacity as required

            svgRoot.AppendChild(circle);

            // Save to a temporary file – required before using a ResourceHandler.
            doc.Save(tempSvgPath);
        }

        // -----------------------------------------------------------------
        // 2. Load the saved SVG and store it together with its resources
        //    into a ZIP archive using the custom handler.
        // -----------------------------------------------------------------
        using (var doc = new SVGDocument(tempSvgPath))
        {
            using (var handler = new ZipResourceHandler(zipPath))
            {
                doc.Save(handler);
            }
        }

        // Clean up the temporary SVG file.
        if (File.Exists(tempSvgPath))
            File.Delete(tempSvgPath);

        Console.WriteLine($"Saved {zipPath}");
    }
}
