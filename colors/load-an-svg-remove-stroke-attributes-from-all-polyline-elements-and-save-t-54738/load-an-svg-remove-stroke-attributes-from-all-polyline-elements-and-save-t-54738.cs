// Task: Load an SVG, remove stroke attributes from all polyline elements, and save to a zip archive;
//       implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with
//       local resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom ResourceHandler that writes SVG resources into a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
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
            _streamsCounter = 0;
        }

        // Called for each resource (e.g., linked images, CSS) during Save().
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Determine the entry name inside the ZIP.
            string zipUri = (_streamsCounter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(
                    Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                    Path.GetFileName(resource.OriginalUrl.Href));

            string prefix = _initialized ? "my_" : string.Empty;
            if (!_initialized) _initialized = true;

            // Create the entry and write the resource data.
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
            // Input SVG file (present in the working directory)
            const string inputSvg = "input.svg";

            // Output ZIP archive that will contain the modified SVG and its resources
            const string outputZip = "output.zip";

            // Load the SVG document
            using (SVGDocument doc = new SVGDocument(inputSvg))
            {
                // Remove the 'stroke' attribute from every <polyline> element
                var polylines = doc.RootElement.GetElementsByTagName("polyline");
                foreach (Element element in polylines)
                {
                    element.RemoveAttribute("stroke");
                }

                // Save the document together with its resources into a ZIP archive
                using (var handler = new ZipResourceHandler(outputZip))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine("Saved output.zip");
        }
    }
}
