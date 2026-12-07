// Task: Create a polyline, define its points attribute, append to root, and save to a zip archive; implement
//       the documented custom ResourceHandler using System.IO.Compression and package the SVG with local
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

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // First resource is the main SVG document; subsequent ones are linked resources.
            string zipUri = (_streamsCounter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(
                    Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                    Path.GetFileName(resource.OriginalUrl.Href));

            string prefix = _initialized ? "my_" : "";
            if (!_initialized) _initialized = true;

            using (Stream entryStream = _archive.CreateEntry(prefix + zipUri).Open())
            {
                // Save the resource (SVG or external file) into the zip entry.
                resource.WithOutputUrl(new Url("file:///" + prefix + zipUri)).Save(entryStream, context);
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
            // Path to the source SVG file (already present in the sandbox)
            const string inputSvg = "input.svg";

            // Path for the resulting ZIP archive
            string zipPath = "output.zip";

            // Load the existing SVG document
            using (SVGDocument doc = new SVGDocument(inputSvg))
            {
                // Create a <polyline> element with points and styling using the builder API
                SVGPolylineElement polyline = new SVGPolylineElementBuilder()
                    .Points(new double[] { 50, 50, 150, 50, 150, 150, 50, 150 })
                    .Stroke(System.Drawing.Color.DarkSlateGray)
                    .Fill(Paint.None)
                    .StrokeWidth(3)
                    .Build(doc);

                // Append the polyline to the root <svg> element
                doc.RootElement.AppendChild(polyline);

                // Save the SVG together with its resources into a ZIP archive using the custom handler
                using (var handler = new ZipResourceHandler(zipPath))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine("Saved output.zip");
        }
    }
}
