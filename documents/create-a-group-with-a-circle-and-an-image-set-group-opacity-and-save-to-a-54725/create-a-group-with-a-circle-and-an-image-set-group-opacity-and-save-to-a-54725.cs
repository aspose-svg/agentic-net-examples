// Task: Create a group with a circle and an <image>, set group opacity, and save to a zip archive; implement
//       the documented custom ResourceHandler using System.IO.Compression and package the SVG with local
//       resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using Url = Aspose.Svg.Url;

class MyHandler : ResourceHandler, IDisposable
{
    private FileStream _zipStream;
    private ZipArchive _archive;
    private int _counter;

    public MyHandler(string archivePath)
    {
        DisposeArchive();
        _zipStream = new FileStream(archivePath, FileMode.Create);
        _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        _counter = 0;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        string entryName = Path.GetFileName(resource.OriginalUrl.Href);
        using (Stream entryStream = _archive.CreateEntry(entryName).Open())
        {
            resource.WithOutputUrl(new Url("file:///" + entryName)).Save(entryStream, context);
        }
        _counter++;
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        return Path.GetFileName(resource.OriginalUrl.Href);
    }

    private void DisposeArchive()
    {
        if (_archive != null)
        {
            _archive.Dispose();
            _archive = null;
        }
        if (_zipStream != null)
        {
            _zipStream.Dispose();
            _zipStream = null;
        }
        _counter = 0;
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

        // Create a new SVG document.
        using (var doc = new SVGDocument())
        {
            var svgRoot = doc.RootElement;

            // Build a <g> element and set its opacity.
            var groupBuilder = new SVGGElementBuilder()
                .Opacity(0.5);
            var group = groupBuilder.BuildElement(doc);
            svgRoot.AppendChild(group);

            // Create a circle inside the group.
            var circle = (SVGCircleElement)doc.CreateElementNS(SvgNamespace, "circle");
            circle.Cx.BaseVal.Value = 60;
            circle.Cy.BaseVal.Value = 60;
            circle.R.BaseVal.Value = 40;
            circle.SetAttribute("fill", "red");
            group.AppendChild(circle);

            // Create an <image> element that references a local PNG file.
            var image = (SVGImageElement)doc.CreateElementNS(SvgNamespace, "image");
            image.X.BaseVal.Value = 130;
            image.Y.BaseVal.Value = 20;
            image.Width.BaseVal.Value = 96;
            image.Height.BaseVal.Value = 64;
            image.Href.BaseVal = "image.png"; // local resource
            group.AppendChild(image);

            // Save the document temporarily so that relative resources have a base URI.
            const string tempSvgPath = "temp.svg";
            doc.Save(tempSvgPath);
        }

        // Load the saved document (now it has a base path) and save it with resources into a ZIP archive.
        const string zipPath = "output.zip";
        using (var loadedDoc = new SVGDocument("temp.svg"))
        {
            using (var handler = new MyHandler(zipPath))
            {
                loadedDoc.Save(handler);
            }
        }

        // Clean up the temporary SVG file.
        if (File.Exists("temp.svg"))
            File.Delete("temp.svg");

        Console.WriteLine("Saved " + zipPath);
    }
}
