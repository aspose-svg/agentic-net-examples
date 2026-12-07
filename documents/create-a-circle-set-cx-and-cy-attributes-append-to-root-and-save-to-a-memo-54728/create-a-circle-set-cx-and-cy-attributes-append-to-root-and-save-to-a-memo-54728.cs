// Task: Create a circle, set cx and cy attributes, append to root, and save to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

class Program
{
    // Custom resource handler that writes the SVG document into a MemoryStream.
    class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream { get; } = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a virtual memory URL and save its bytes into the stream.
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Create a new empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Build a <circle> element with centre coordinates and a radius.
            SVGCircleElement circle = new SVGCircleElementBuilder()
                .Cx(100).Cy(80).R(40)               // set cx, cy and radius
                .Build(document);                    // create the element in the document

            // Append the circle to the root <svg> element.
            document.RootElement.AppendChild(circle);

            // Save the document into a memory stream via the custom handler.
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the resulting SVG bytes to a file in the working directory.
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());

            Console.WriteLine("Saved output.svg");
        }
    }
}
