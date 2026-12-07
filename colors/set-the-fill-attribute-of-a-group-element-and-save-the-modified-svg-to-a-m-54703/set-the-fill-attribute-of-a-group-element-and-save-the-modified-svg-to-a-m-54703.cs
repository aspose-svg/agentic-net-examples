// Task: Set the fill attribute of a group element and save the modified SVG to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

class Program
{
    // Custom resource handler that writes the SVG document into a memory stream.
    class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a memory URL and save its content into the stream.
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Load the SVG file from the working directory.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the first <g> element and set its fill attribute.
            SVGGElement group = document.QuerySelector("g") as SVGGElement;
            if (group == null)
                throw new InvalidOperationException("No <g> element found in the SVG.");

            group.SetAttribute("fill", "#00ff00"); // set fill to green

            // Save the document into a memory stream via the custom handler.
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the memory stream contents to a local SVG file.
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());
        }

        Console.WriteLine("Saved output.svg");
    }
}
