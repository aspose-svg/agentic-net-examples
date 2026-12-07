// Task: Build an SVG document and package it into a local ZIP archive using the documented custom
//       ResourceHandler implementation and System.IO.Compression; save the resulting artifact to a local
//       file.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom handler that writes the SVG document and its resources into a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
    {
        private FileStream _zipStream;
        private ZipArchive _archive;
        private int _streamsCounter;
        private bool _initialized;

        public ZipResourceHandler(string archivePath)
        {
            DisposeArchive();
            // Create the archive file – read/write is required for Update mode.
            _zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite);
            _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
            _initialized = false;
        }

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            string entryName = (_streamsCounter++ == 0)
                ? "document.svg"
                : Path.GetFileName(resource.OriginalUrl.Href);

            string prefix = _initialized ? "my_" : "";
            if (!_initialized) _initialized = true;

            using (Stream entryStream = _archive.CreateEntry(prefix + entryName).Open())
            {
                resource
                    .WithOutputUrl(new Url("file:///" + prefix + entryName))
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
            // Build a minimal SVG document.
            using (SVGDocument doc = new SVGDocument())
            {
                // Save the document into a ZIP archive using the custom handler.
                const string zipPath = "output.zip";
                using (var handler = new ZipResourceHandler(zipPath))
                {
                    doc.Save(handler);
                }

                Console.WriteLine($"Saved {zipPath}");
            }
        }
    }
}
