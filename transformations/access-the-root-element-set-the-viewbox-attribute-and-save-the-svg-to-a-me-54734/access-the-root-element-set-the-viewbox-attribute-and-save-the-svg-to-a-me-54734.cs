// Task: Access the root element, set the viewBox attribute, and save the SVG to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

class Program
{
    // Custom ResourceHandler that writes the SVG document (and its resources) to a MemoryStream.
    class MemorySvgHandler : ResourceHandler
    {
        public MemoryStream Stream { get; } = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            var memoryUrl = new Url("output.svg", "memory:///");
            resource.WithOutputUrl(memoryUrl).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Access the root <svg> element.
            var root = document.RootElement;

            // Change the viewBox attribute to a different value.
            root.SetAttribute("viewBox", "0 0 800 600");

            // Example modification: change the fill color of the rectangle with id="rect1".
            var rect = document.QuerySelector("#rect1");
            if (rect != null)
            {
                rect.SetAttribute("fill", "red");
            }

            // Save the document into a memory stream via the custom handler.
            var handler = new MemorySvgHandler();
            document.Save(handler);

            // Write the stream contents to a local SVG file.
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());

            Console.WriteLine("Saved output.svg");
        }
    }
}
