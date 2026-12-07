// Task: Use ZipResourceHandler to rename embedded image resources while saving the SVG to a zip archive;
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
    // Custom handler that stores each external resource in a zip archive
    // and renames the resource entry to "renamed_<originalFileName>"
    class ZipResourceHandler : ResourceHandler, IDisposable
    {
        private readonly FileStream _zipStream;
        private readonly ZipArchive _archive;

        public ZipResourceHandler(string archivePath)
        {
            _zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite);
            _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
        }

        // Write the resource data into the zip archive
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Build the renamed entry name from the original file name
            string entryName = "renamed_" + Path.GetFileName(resource.OriginalUrl.Href);

            // Create the zip entry
            ZipArchiveEntry entry = _archive.CreateEntry(entryName);
            using (Stream entryStream = entry.Open())
            {
                // Let Aspose.SVG write the resource content to the entry stream
                resource.WithOutputUrl(new Url("file:///" + entryName)).Save(entryStream, context);
            }
        }

        // Return the new reference that will be written into the SVG
        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            return "renamed_" + Path.GetFileName(resource.OriginalUrl.Href);
        }

        public void Dispose()
        {
            _archive?.Dispose();
            _zipStream?.Dispose();
        }
    }

    class Program
    {
        static void Main()
        {
            // Ensure a sample image exists (image.png is provided in the working directory)

            // Create a simple SVG that references the existing image.png
            const string sourceSvgPath = "source.svg";
            string svgContent =
                @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">" +
                @"<image href=""image.png"" width=""96"" height=""64""/>" +
                @"</svg>";
            File.WriteAllText(sourceSvgPath, svgContent);

            // Load the SVG document from the file (base folder is the file's directory)
            using (SVGDocument doc = new SVGDocument(sourceSvgPath))
            {
                const string outputZipPath = "output.zip";

                // Save the document together with its resources using the custom handler
                using (ZipResourceHandler handler = new ZipResourceHandler(outputZipPath))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine("Saved output.zip");
        }
    }
}
