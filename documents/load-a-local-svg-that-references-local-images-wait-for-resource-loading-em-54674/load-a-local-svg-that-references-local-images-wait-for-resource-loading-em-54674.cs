// Task: Load a local SVG that references local images, wait for resource loading, embed those image
//       resources through the documented resource handler, and save a self-contained SVG.

using System;
using System.IO;
using System.Threading;
using Aspose.Svg;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;
using Aspose.Svg.Saving;

class EmbeddingHandler : ResourceHandler
{
    public MemoryStream Document { get; } = new MemoryStream();
    private bool _started;

    // Called for each resource (including the document itself)
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Save the document only once, to avoid re‑entering the Save call
        if (_started) return;
        _started = true;
        // Write the SVG document into the in‑memory stream
        resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Document, context);
    }

    // Called when a reference to a resource must be written into the SVG
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Resolve the original file path
        string path = File.Exists(resource.OriginalReference ?? "")
            ? resource.OriginalReference
            : new Uri(resource.OriginalUrl.Href).LocalPath;

        string mime = MimeFor(Path.GetExtension(path));
        if (mime == null) return resource.OriginalReference; // leave unchanged

        // Embed as data‑uri
        string base64 = Convert.ToBase64String(File.ReadAllBytes(path));
        return $"data:{mime};base64,{base64}";
    }

    private static string MimeFor(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".png"  => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg"=> "image/jpeg",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".ttf" => "font/ttf",
            ".woff"=> "font/woff",
            ".js"  => "application/javascript",
            ".css" => "text/css",
            _ => null,
        };
    }
}

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a simple SVG that references a local raster image.
        // -----------------------------------------------------------------
        const string sourceSvgPath = "source.svg";
        string svgContent =
            "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"96\" height=\"64\">" +
            "<image href=\"image.png\" width=\"96\" height=\"64\"/></svg>";
        File.WriteAllText(sourceSvgPath, svgContent);

        // -----------------------------------------------------------------
        // 2. Load the SVG and wait until all external resources are ready.
        // -----------------------------------------------------------------
        using (var document = new SVGDocument())
        {
            var ready = new ManualResetEvent(false);
            document.OnReadyStateChange += (sender, ev) =>
            {
                if (document.ReadyState == "complete")
                    ready.Set();
            };

            // Navigate to the file (base URI is the current directory)
            var url = new Url(Path.GetFullPath(sourceSvgPath), Directory.GetCurrentDirectory());
            document.Navigate(url);

            // Block the thread until loading finishes
            ready.WaitOne();

            // -----------------------------------------------------------------
            // 3. Save the document with embedded resources using a custom handler.
            // -----------------------------------------------------------------
            var handler = new EmbeddingHandler();
            document.Save(handler);                     // triggers HandleResource / HandleResourceReference
            File.WriteAllBytes("output.svg", handler.Document.ToArray());
        }

        Console.WriteLine("Saved output.svg");
    }
}
