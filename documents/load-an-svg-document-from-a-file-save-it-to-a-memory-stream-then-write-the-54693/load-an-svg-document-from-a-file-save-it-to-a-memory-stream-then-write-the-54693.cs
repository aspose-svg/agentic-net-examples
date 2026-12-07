// Task: Load an SVG document from a file, save it to a memory stream, then write the stream to
//       output_from_stream.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgMemorySaveExample
{
    // Custom resource handler that writes the SVG document into a MemoryStream.
    class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream = new MemoryStream();

        // Called for each resource (the main SVG document and any linked resources).
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a virtual memory URL and save its bytes into the stream.
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // Load the SVG file from the working directory.
            using (SVGDocument document = new SVGDocument("input.svg"))
            {
                // Save the document into the memory stream via the custom handler.
                var handler = new MemoryResourceHandler();
                document.Save(handler);

                // Write the memory stream contents to the final output file.
                handler.Stream.Position = 0;
                using (FileStream file = new FileStream("output_from_stream.svg", FileMode.Create, FileAccess.Write))
                {
                    handler.Stream.CopyTo(file);
                }

                Console.WriteLine("Saved output_from_stream.svg");
            }
        }
    }
}
