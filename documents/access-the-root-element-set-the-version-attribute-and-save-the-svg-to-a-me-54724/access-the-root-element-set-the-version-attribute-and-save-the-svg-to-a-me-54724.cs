// Task: Access the root element, set the version attribute, and save the SVG to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class MemoryResourceHandler : ResourceHandler
{
    // Stream that will hold the saved SVG data
    public MemoryStream Stream = new MemoryStream();

    // Called for each resource (including the main SVG document)
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Direct the resource to a memory URL and save it into the stream
        resource
            .WithOutputUrl(new Url("output.svg", "memory:///"))
            .Save(Stream, context);
    }
}

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        using (SVGDocument document = new SVGDocument())
        {
            // Access the root <svg> element and set its version attribute
            document.RootElement.SetAttribute("version", "1.2");

            // Save the document into a memory stream via the custom handler
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the memory stream contents to a local file
            handler.Stream.Position = 0;
            using (FileStream file = new FileStream("output.svg", FileMode.Create, FileAccess.Write))
            {
                handler.Stream.CopyTo(file);
            }

            Console.WriteLine("Saved output.svg");
        }
    }
}
