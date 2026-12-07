// Task: Load an SVG document from a memory stream and save it as streamed_input.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgStreamExample
{
    // ResourceHandler that writes the saved SVG into a MemoryStream.
    internal class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a memory URL and save it into the MemoryStream.
            resource
                .WithOutputUrl(new Url("output.svg", "memory:///"))
                .Save(Stream, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // Load the source SVG file into a memory stream.
            using (var inputStream = new MemoryStream(File.ReadAllBytes("input.svg")))
            {
                // Create an SVGDocument from the memory stream (base URI set to current folder).
                using (var document = new SVGDocument(inputStream, "."))
                {
                    // Save the document into a memory stream via the custom handler.
                    var handler = new MemoryResourceHandler();
                    document.Save(handler);

                    // Write the in‑memory SVG to the required output file.
                    handler.Stream.Position = 0;
                    using (var fileStream = new FileStream("streamed_input.svg", FileMode.Create, FileAccess.Write))
                    {
                        handler.Stream.CopyTo(fileStream);
                    }

                    Console.WriteLine("Saved streamed_input.svg");
                }
            }
        }
    }
}
