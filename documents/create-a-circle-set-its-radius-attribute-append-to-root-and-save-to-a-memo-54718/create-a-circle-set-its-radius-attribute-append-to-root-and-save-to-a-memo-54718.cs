// Task: Create a circle, set its radius attribute, append to root, and save to a memory stream; write the
//       resulting stream bytes to a local SVG file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using Url = Aspose.Svg.Url;

class MemoryResourceHandler : ResourceHandler
{
    public MemoryStream Stream { get; } = new MemoryStream();

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Direct the resource to the in‑memory stream using a dummy memory URL.
        resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
    }
}

class Program
{
    static void Main()
    {
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Create an empty SVG document.
        using (SVGDocument document = new SVGDocument())
        {
            // Root <svg> element.
            SVGSVGElement root = document.RootElement;

            // Create a <circle> element and set its radius.
            SVGCircleElement circle = (SVGCircleElement)document.CreateElementNS(SvgNamespace, "circle");
            circle.R.BaseVal.Value = 50; // radius

            // Append the circle to the document root.
            root.AppendChild(circle);

            // Save the document into a memory stream via a custom resource handler.
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Write the in‑memory SVG data to a file.
            handler.Stream.Position = 0;
            using (FileStream file = new FileStream("output.svg", FileMode.Create, FileAccess.Write))
            {
                handler.Stream.CopyTo(file);
            }
        }

        Console.WriteLine("Saved output.svg");
    }
}
