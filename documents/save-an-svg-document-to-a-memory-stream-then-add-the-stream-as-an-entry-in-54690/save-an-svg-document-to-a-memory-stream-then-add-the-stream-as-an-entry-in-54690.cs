// Task: Save an SVG document to a memory stream, then add the stream as an entry in archive.zip.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Svg;
using Aspose.Svg.Saving.ResourceHandlers;
using Aspose.Svg.Saving;

namespace SvgToZipExample
{
    // Resource handler that captures the SVG document into a memory stream.
    internal class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream { get; } = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a virtual memory URL and save it into the stream.
            resource
                .WithOutputUrl(new Url("output.svg", "memory:///"))
                .Save(Stream, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // Create an empty SVG document.
            using (var document = new SVGDocument())
            {
                // Save the document into a memory stream via the custom handler.
                var memoryHandler = new MemoryResourceHandler();
                document.Save(memoryHandler);

                // Ensure the stream is ready for reading.
                memoryHandler.Stream.Position = 0;

                // Create a ZIP archive and add the SVG stream as an entry.
                using (var zipFile = new FileStream("archive.zip", FileMode.Create))
                using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                {
                    var entry = archive.CreateEntry("output.svg");
                    using (var entryStream = entry.Open())
                    {
                        memoryHandler.Stream.CopyTo(entryStream);
                    }
                }
            }

            Console.WriteLine("Saved archive.zip");
        }
    }
}
