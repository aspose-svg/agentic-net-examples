// Task: Load an SVG, change fill attributes of all circles, and save to a zip archive; implement the
//       documented custom ResourceHandler using System.IO.Compression and package the SVG with local
//       resources.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom ResourceHandler that writes each resource into a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
    {
        private FileStream _zipStream;
        private ZipArchive _archive;
        private int _counter;
        private bool _initialized;

        public ZipResourceHandler(string archivePath)
        {
            DisposeArchive();
            _zipStream = new FileStream(archivePath, FileMode.Create);
            _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
            _counter = 0;
            _initialized = false;
        }

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Determine the entry name inside the ZIP.
            string zipEntry = (_counter++ == 0)
                ? Path.GetFileName(resource.OriginalUrl.Href)
                : Path.Combine(
                    Path.GetFileName(Path.GetDirectoryName(resource.OriginalUrl.Href) ?? string.Empty),
                    Path.GetFileName(resource.OriginalUrl.Href));

            // Optional prefix for subsequent resources.
            string prefix = _initialized ? "my_" : string.Empty;
            _initialized = true;

            // Create the entry and let Aspose.SVG write the resource into it.
            using (Stream entryStream = _archive.CreateEntry(prefix + zipEntry).Open())
            {
                resource.WithOutputUrl(new Url("file:///" + prefix + zipEntry))
                        .Save(entryStream, context);
            }
        }

        private void DisposeArchive()
        {
            _archive?.Dispose();
            _archive = null;
            _zipStream?.Dispose();
            _zipStream = null;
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
            // Load the source SVG file.
            using (SVGDocument doc = new SVGDocument("input.svg"))
            {
                // Change the fill attribute of every <circle> element.
                var circles = doc.GetElementsByTagName("circle");
                foreach (var node in circles)
                {
                    if (node is SVGCircleElement circle)
                    {
                        circle.SetAttribute("fill", "#FF0000"); // red fill
                    }
                }

                // Save the modified SVG together with its resources into a ZIP archive.
                using (var handler = new ZipResourceHandler("output.zip"))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine("Saved output.zip");
        }
    }
}
