// Task: Load an SVG document from a memory stream, change its viewBox, and save as SVGZ using
//       SVGSaveFormat.SVGZ.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using System.Linq;

// Alias the Aspose.Svg.Url type to avoid conflicts with System.Url
using Url = Aspose.Svg.Url;

class Program
{
    // Custom resource handler that writes the saved SVG/Z data into a memory stream
    private class MemoryResourceHandler : ResourceHandler
    {
        public MemoryStream Stream = new MemoryStream();

        public override void HandleResource(Resource resource, ResourceHandlingContext context)
        {
            // Direct the resource to a dummy memory URL and save its bytes into the stream
            resource.WithOutputUrl(new Url("output.svg", "memory:///")).Save(Stream, context);
        }
    }

    static void Main()
    {
        // Load the SVG markup from the file into a memory stream
        byte[] svgBytes = File.ReadAllBytes("input.svg");
        using var inputStream = new MemoryStream(svgBytes);

        // Create an SVGDocument from the memory stream (base URI is the current folder)
        using var document = new SVGDocument(inputStream, ".");

        // Change the viewBox of the root <svg> element
        document.RootElement.SetAttribute("viewBox", "0 0 800 600");

        // Prepare the custom handler that will capture the SVGZ output in memory
        var handler = new MemoryResourceHandler();

        // Save the document as SVGZ directly into the handler's memory stream
        document.Save(handler, SVGSaveFormat.SVGZ);

        // Write the compressed data to a file in the working directory
        File.WriteAllBytes("output.svgz", handler.Stream.ToArray());

        Console.WriteLine("Saved output.svgz");
    }
}
