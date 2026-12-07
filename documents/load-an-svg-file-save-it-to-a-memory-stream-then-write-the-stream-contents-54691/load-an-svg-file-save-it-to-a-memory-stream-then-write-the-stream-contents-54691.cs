// Task: Load an SVG file, save it to a memory stream, then write the stream contents to memory_saved.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

namespace SvgMemorySaveExample
{
    // Custom resource handler that writes the main SVG document to a memory stream.
    internal class MemoryResourceHandler : ResourceHandler
    {
        // Stream that will receive the saved SVG content.
        public MemoryStream Stream = new MemoryStream();

        // Called for each resource (including the main document) during Save().
        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Set a dummy output URL with the "memory" scheme, then save the resource into the stream.
            resource
                .WithOutputUrl(new Url("output.svg", "memory:///"))
                .Save(Stream, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // Load the SVG file from the working directory (e.g., "input.svg").
            using (SVGDocument document = new SVGDocument("input.svg"))
            {
                // Create the memory‑based resource handler.
                var handler = new MemoryResourceHandler();

                // Save the document (and its resources) into the handler's memory stream.
                document.Save(handler);
                
                // Ensure the stream is ready for reading from the beginning.
                handler.Stream.Position = 0;

                // Write the in‑memory SVG data to a file named "memory_saved.svg".
                using (FileStream file = new FileStream("memory_saved.svg", FileMode.Create, FileAccess.Write))
                {
                    handler.Stream.CopyTo(file);
                }

                // Optionally dispose the memory stream now that we're done.
                handler.Stream.Dispose();
            }

            Console.WriteLine("Saved memory_saved.svg");
        }
    }
}
