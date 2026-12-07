// Task: Apply ZipResourceHandler to compress embedded bitmap resources while saving the SVG to a zip
//       archive; implement the documented custom ResourceHandler using System.IO.Compression and package the
//       SVG with local resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom ResourceHandler that stores the SVG and its resources in a ZIP archive.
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

        // Called for each resource referenced by the SVG.
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Determine the entry name inside the zip.
            string zipUri = (_streamsCounter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(
                    Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                    Path.GetFileName(resource.OriginalUrl.Href));

            // Optional prefix for subsequent resources.
            string prefix = string.Empty;
            if (_initialized)
                prefix = "my_";
            else
                _initialized = true;

            // Create the zip entry and save the resource into it.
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
            // Input SVG that contains bitmap resources (e.g., <image> elements).
            const string inputPath = "input.svg";

            // Output ZIP archive that will contain the SVG and its compressed resources.
            const string outputArchive = "output.zip";

            // Load the SVG document.
            using (SVGDocument doc = new SVGDocument(inputPath))
            {
                // Save the document and its resources into the ZIP archive using the custom handler.
                using (var handler = new ZipResourceHandler(outputArchive))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine($"Saved {outputArchive}");
        }
    }
}
