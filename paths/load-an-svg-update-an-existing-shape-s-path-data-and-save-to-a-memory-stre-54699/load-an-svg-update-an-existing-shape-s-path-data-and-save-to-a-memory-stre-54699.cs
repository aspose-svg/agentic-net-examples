// Task: Load an SVG, update an existing shape's path data, and save to a memory stream; write the resulting
//       stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;
using Aspose.Svg.Saving;

class MemoryResourceHandler : ResourceHandler
{
    // Stream that will receive the SVG document content.
    public MemoryStream Stream { get; } = new MemoryStream();

    // Called by Aspose.SVG when a resource (the main SVG document) needs to be saved.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Direct the resource to a virtual memory URL and write it into the MemoryStream.
        resource
            .WithOutputUrl(new Url("output.svg", "memory:///"))
            .Save(Stream, context);
    }
}

class Program
{
    static void Main()
    {
        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument("input.svg"))
        {
            // Find the <path> element with id="path1".
            SVGPathElement path = document.QuerySelector("#path1") as SVGPathElement;
            if (path == null)
                throw new InvalidOperationException("Path element with id 'path1' not found.");

            // Update its path data.
            path.SetAttribute("d", "M10 10 L200 10 L200 200 L10 200 Z");

            // Save the document into a memory stream via the custom handler.
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the stream contents to a physical SVG file.
            File.WriteAllBytes("output.svg", handler.Stream.ToArray());
        }

        Console.WriteLine("Saved output.svg");
    }
}
