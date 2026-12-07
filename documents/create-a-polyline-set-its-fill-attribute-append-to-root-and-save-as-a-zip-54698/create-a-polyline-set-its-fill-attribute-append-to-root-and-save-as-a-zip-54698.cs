// Task: Create a polyline, set its fill attribute, append to root, and save as a zip archive; implement the
//       documented custom ResourceHandler using System.IO.Compression and package the SVG with local
//       resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom ResourceHandler that writes the SVG and its resources into a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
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

        // Called for each resource (the main SVG document and any linked files).
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Determine the entry name inside the ZIP.
            string zipUri = (_streamsCounter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                               Path.GetFileName(resource.OriginalUrl.Href));

            // Optional prefix for demonstration purposes.
            string prefix = _initialized ? "my_" : "";
            if (!_initialized) _initialized = true;

            // Create the entry and let Aspose.SVG write the resource into it.
            using (Stream entryStream = _archive.CreateEntry(prefix + zipUri).Open())
            {
                resource.WithOutputUrl(new Url("file:///" + prefix + zipUri))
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
            // Input SVG file (already present in the sandbox).
            const string inputSvg = "input.svg";

            // Output ZIP archive that will contain the SVG and its resources.
            const string outputZip = "output.zip";

            // Load the existing SVG document.
            using (SVGDocument doc = new SVGDocument(inputSvg))
            {
                // Build a polyline element with three points.
                SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                    .Points(new double[] { 50, 50, 150, 50, 100, 150 })
                    .Build(doc);

                // Set the fill attribute (e.g., light blue).
                polyline.SetAttribute("fill", "#ADD8E6");

                // Append the polyline to the root <svg> element.
                doc.RootElement.AppendChild(polyline);

                // Save the document and its resources into a ZIP archive using the custom handler.
                using (var zipHandler = new ZipResourceHandler(outputZip))
                {
                    doc.Save(zipHandler);
                }
            }

            Console.WriteLine($"Saved {outputZip}");
        }
    }
}
