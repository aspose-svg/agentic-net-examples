// Task: Use the builder API to create multiple circles and polylines, then save the SVG to a zip archive;
//       implement the documented custom ResourceHandler using System.IO.Compression and package the SVG with
//       local resources.

using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using Url = Aspose.Svg.Url;

namespace SvgZipExample
{
    // Custom handler that writes each resource into a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
    {
        private FileStream _zipStream;
        private ZipArchive _archive;
        private int _streamsCounter;

        public ZipResourceHandler(string archivePath)
        {
            DisposeArchive();
            _zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite);
            _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
            _streamsCounter = 0;
        }

        // Store the resource data in the archive.
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            string entryName;
            if (_streamsCounter == 0)
                entryName = "document.svg";
            else
                entryName = Path.GetFileName(resource.OriginalUrl.Href);

            _streamsCounter++;

            using (Stream entryStream = _archive.CreateEntry(entryName).Open())
            {
                resource.WithOutputUrl(new Url("file:///" + entryName))
                        .Save(entryStream, context);
            }
        }

        // Ensure the reference written into the SVG matches the entry name.
        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            if (_streamsCounter == 0)
                return "document.svg";

            return Path.GetFileName(resource.OriginalUrl.Href);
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
            // Create a new empty SVG document.
            using (var document = new SVGDocument())
            {
                // Build the <svg> root with circles and polylines.
                new SVGSVGElementBuilder()
                    .Width(400).Height(300)
                    // First circle
                    .AddCircle(c => c
                        .Cx(80).Cy(80).R(40)
                        .Fill(Color.Red)
                        .Stroke(Color.Black)
                        .StrokeWidth(2))
                    // Second circle
                    .AddCircle(c => c
                        .Cx(200).Cy(120).R(30)
                        .Fill(Color.Green)
                        .Stroke(Color.Black)
                        .StrokeWidth(2))
                    // Third circle
                    .AddCircle(c => c
                        .Cx(320).Cy(80).R(25)
                        .Fill(Color.Blue)
                        .Stroke(Color.Black)
                        .StrokeWidth(2))
                    // First polyline
                    .AddPolyline(p => p
                        .Points(new double[] { 50, 200, 150, 150, 250, 200, 350, 150 })
                        .Fill(Color.Transparent)
                        .Stroke(Color.Purple)
                        .StrokeWidth(3))
                    // Second polyline
                    .AddPolyline(p => p
                        .Points(new double[] { 100, 250, 200, 220, 300, 250 })
                        .Fill(Color.Transparent)
                        .Stroke(Color.Orange)
                        .StrokeWidth(3))
                    // Build the SVG element into the document.
                    .Build(document.RootElement);

                // Save the document temporarily to give it a proper OriginalUrl.
                string tempPath = Path.Combine(Path.GetTempPath(), "temp.svg");
                document.Save(tempPath);

                // Load the saved document and package it with resources into a ZIP archive.
                using (var loadedDoc = new SVGDocument(tempPath))
                {
                    using (var handler = new ZipResourceHandler("output.zip"))
                    {
                        loadedDoc.Save(handler);
                    }
                }

                // Clean up the temporary file.
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }

            Console.WriteLine("Saved output.zip");
        }
    }
}
