// Task: Load three local SVG documents using the same local CSS user stylesheet, pass all three documents to
//       SvgRenderer.Render with a PdfDevice, and save a three-page PDF.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Create a simple CSS stylesheet if it does not exist.
        const string cssPath = "style.css";
        if (!File.Exists(cssPath))
        {
            File.WriteAllText(cssPath,
                ".shape { fill: #ff0000; stroke: #000000; stroke-width: 1; }");
        }

        // Read the CSS content.
        string css = File.ReadAllText(cssPath);

        // Configure the environment and apply the user stylesheet.
        var configuration = new Configuration();
        configuration.GetService<IUserAgentService>().UserStyleSheet = css;

        // Load the three SVG documents with the same configuration.
        using (SVGDocument doc1 = new SVGDocument("input.svg", configuration))
        using (SVGDocument doc2 = new SVGDocument("shapes.svg", configuration))
        using (SVGDocument doc3 = new SVGDocument("text.svg", configuration))
        // Create the PDF rendering device.
        using (PdfDevice device = new PdfDevice("output.pdf"))
        // Create the SVG renderer.
        using (SvgRenderer renderer = new SvgRenderer())
        {
            // Render all three documents; each will become a separate PDF page.
            renderer.Render(device, doc1, doc2, doc3);
        }

        Console.WriteLine("Saved output.pdf");
    }
}
