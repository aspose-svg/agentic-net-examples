// Task: Load a local SVG with a local user stylesheet, optimize it with SVGOptimizer.Optimize, and render
//       the resulting document to PDF; save the resulting artifact to a local file.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;
using Aspose.Svg.Toolkit.Optimizers;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Ensure a user stylesheet exists (create a simple one if missing)
        const string cssFileName = "user.css";
        if (!File.Exists(cssFileName))
        {
            File.WriteAllText(cssFileName, ".shape { fill: red; }");
        }

        // Read the stylesheet content
        string userCss = File.ReadAllText(cssFileName);

        // Create a configuration and attach the user stylesheet
        var configuration = new Configuration();
        configuration.GetService<IUserAgentService>().UserStyleSheet = userCss;

        // Load the SVG document with the configured environment
        using (var document = new SVGDocument("input.svg", configuration))
        {
            // Optimize the SVG using default options
            SVGOptimizer.Optimize(document);

            // Render the optimized SVG to a PDF file
            using (var renderer = new SvgRenderer())
            using (var pdfDevice = new PdfDevice("output.pdf"))
            {
                renderer.Render(pdfDevice, document);
            }
        }

        Console.WriteLine("Saved output.pdf");
    }
}
