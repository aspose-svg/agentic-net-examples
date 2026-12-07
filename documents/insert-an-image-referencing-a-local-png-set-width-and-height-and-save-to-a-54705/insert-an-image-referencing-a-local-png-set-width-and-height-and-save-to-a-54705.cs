// Task: Insert an <image> referencing a local PNG, set width and height, and save to a zip archive;
//       implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with
//       local resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom ResourceHandler that writes each resource into a Zip archive.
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

        // Called for every external resource (e.g., the PNG image) referenced by the SVG.
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Build a relative path inside the zip for the resource.
            string zipUri = (_streamsCounter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(
                    Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href)),
                    Path.GetFileName(resource.OriginalUrl.Href));

            // Optional prefix for subsequent resources (demonstrates handling order).
            string prefix = _initialized ? "my_" : "";
            if (!_initialized) _initialized = true;

            // Create the entry and let Aspose.SVG write the resource data.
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
            // -----------------------------------------------------------------
            // 1. Create a simple SVG that references the local PNG image.
            // -----------------------------------------------------------------
            const string svgFileName = "temp.svg";
            const string pngFileName = "image.png";

            // The SVG references the PNG via a relative href and sets explicit size.
            string svgContent =
                $"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>\n" +
                $"  <image href='{pngFileName}' width='96' height='64'/>\n" +
                $"</svg>";

            File.WriteAllText(svgFileName, svgContent);

            // -----------------------------------------------------------------
            // 2. Load the SVG document.
            // -----------------------------------------------------------------
            using (var doc = new SVGDocument(svgFileName))
            {
                // -----------------------------------------------------------------
                // 3. Save the SVG together with its external PNG into a ZIP archive.
                // -----------------------------------------------------------------
                const string zipPath = "output.zip";
                using (var zipHandler = new ZipResourceHandler(zipPath))
                {
                    doc.Save(zipHandler);
                }

                Console.WriteLine("Saved output.zip");
            }

            // Clean up the temporary SVG file (optional).
            File.Delete(svgFileName);
        }
    }
}
