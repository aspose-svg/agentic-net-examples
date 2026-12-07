// Task: Use the builder API to generate a group of circles and save the SVG to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

namespace SvgMemoryExample
{
    // Custom resource handler that writes the SVG document into a memory stream.
    class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream { get; } = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to the in‑memory URL and save its bytes into the stream.
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    class Program
    {
        static void Main()
        {
            // Create a new SVG document.
            using (var document = new SVGDocument())
            {
                // Build the root <svg> element and a group containing two circles with positions inside the canvas.
                new SVGSVGElementBuilder()
                    .Width(200).Height(200)
                    .AddG(g => g
                        .AddCircle(c => c.Cx(50).Cy(50).R(30).Fill(Color.Red))
                        .AddCircle(c => c.Cx(150).Cy(150).R(20).Fill(Color.Blue)))
                    .Build(document.RootElement);

                // Save the document into a memory stream via the custom handler.
                var handler = new MemoryResourceHandler();
                document.Save(handler);

                // Write the memory stream contents to a local SVG file.
                File.WriteAllBytes("output.svg", handler.Stream.ToArray());

                Console.WriteLine("Saved output.svg");
            }
        }
    }
}
