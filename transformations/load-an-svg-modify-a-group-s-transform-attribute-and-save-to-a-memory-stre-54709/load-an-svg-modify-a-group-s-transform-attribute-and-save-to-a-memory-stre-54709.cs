// Task: Load an SVG, modify a group's transform attribute, and save to a memory stream; write the resulting
//       stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

class Program
{
    // Custom handler that writes the saved SVG into a MemoryStream.
    private class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream { get; } = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // The special "memory:///" scheme tells Aspose.SVG to write to the provided stream.
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Load the source SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Locate the group with id="shapesGroup".
            SVGGElement group = document.GetElementById("shapesGroup") as SVGGElement
                ?? throw new InvalidOperationException("Group 'shapesGroup' not found.");

            // Change its transform attribute (different from any existing value).
            group.SetAttribute("transform", "translate(20,30)");

            // Save the document into a memory stream via the custom handler.
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the stream contents to a physical SVG file.
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());

            Console.WriteLine("Saved output.svg");
        }
    }
}
