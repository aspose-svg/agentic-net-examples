// Task: Load an SVG, edit a path's d attribute, and save the document to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

class Program
{
    // Custom handler that writes the saved SVG into a MemoryStream
    class MemoryResourceHandler : ResourceHandler
    {
        public readonly MemoryStream Stream = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a virtual memory URL and save it into the stream
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Load the SVG file from the working directory
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <path> element in the document
            var pathElement = document.RootElement.QuerySelector("path") as SVGPathElement;
            if (pathElement == null)
                throw new InvalidOperationException("No <path> element found in the SVG.");

            // Replace its 'd' attribute with new path data
            pathElement.SetAttribute("d", "M0 0 L100 0 L100 100 L0 100 Z");

            // Save the modified document into a memory stream via the custom handler
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the stream contents to a physical SVG file
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());
        }

        Console.WriteLine("Saved output.svg");
    }
}
