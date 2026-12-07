// Task: Create a group containing a circle and a polyline, set opacity, and save to a zip archive; implement
//       the documented custom ResourceHandler using System.IO.Compression and package the SVG with local
//       resources.

using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgZipExample
{
    // Custom handler that stores the SVG and its resources in a ZIP archive.
    internal class ZipResourceHandler : ResourceHandler, IDisposable
    {
        private FileStream _zipStream;
        private ZipArchive _archive;
        private int _counter;

        public ZipResourceHandler(string archivePath)
        {
            DisposeArchive();
            _zipStream = new FileStream(archivePath, FileMode.Create, FileAccess.ReadWrite);
            _archive = new ZipArchive(_zipStream, ZipArchiveMode.Update);
            _counter = 0;
        }

        // Build a plain relative entry name for a resource.
        private string GetEntryName(Resource resource)
        {
            string href = resource?.OriginalUrl?.Href ?? string.Empty;
            if (string.IsNullOrEmpty(href) || href.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
                return "document.svg";

            // All other resources keep only their file name.
            return Path.GetFileName(href);
        }

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            string entryName = GetEntryName(resource);
            using (Stream entryStream = _archive.CreateEntry(entryName).Open())
            {
                // Save the resource into the zip entry.
                resource.WithOutputUrl(new Url("file:///" + entryName)).Save(entryStream, context);
            }
            _counter++;
        }

        public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
        {
            // Return the same name that was used for the entry.
            return GetEntryName(resource);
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
            const string outputZip = "output.zip";

            // Create a new SVG document.
            using (SVGDocument doc = new SVGDocument())
            {
                // Root <svg> element.
                SVGSVGElement root = doc.RootElement;

                // Build a <g> (group) element using the builder.
                SVGGElement group = (SVGGElement)new SVGGElementBuilder()
                    .BuildElement(doc);

                // Set group opacity.
                group.SetAttribute("opacity", "0.5");

                // Append the group to the root.
                root.AppendChild(group);

                // ----- Circle -----
                SVGCircleElement circle = (SVGCircleElement)new SVGCircleElementBuilder()
                    .Fill(Color.Red)
                    .Stroke(Color.Black)
                    .BuildElement(doc);

                circle.Cx.BaseVal.Value = 80;
                circle.Cy.BaseVal.Value = 80;
                circle.R.BaseVal.Value = 40;

                group.AppendChild(circle);

                // ----- Polyline -----
                SVGPolylineElement polyline = (SVGPolylineElement)new SVGPolylineElementBuilder()
                    .Stroke(Color.Blue)
                    .BuildElement(doc);

                polyline.SetAttribute("points", "20,20 120,20 120,120");

                group.AppendChild(polyline);

                // Save the document into a ZIP archive using the custom handler.
                using (var handler = new ZipResourceHandler(outputZip))
                {
                    doc.Save(handler);
                }
            }

            Console.WriteLine($"Saved {outputZip}");
        }
    }
}
