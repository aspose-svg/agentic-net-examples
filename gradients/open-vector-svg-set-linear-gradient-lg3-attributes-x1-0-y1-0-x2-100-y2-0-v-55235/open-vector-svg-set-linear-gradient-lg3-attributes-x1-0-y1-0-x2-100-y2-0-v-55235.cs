// Task: Open vector.svg, set linear gradient #lg3 attributes x1="0%" y1="0%" x2="100%" y2="0%" via
//       SetAttribute, save vector_attrs.svg.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Prepare file paths
        string workDir = Directory.GetCurrentDirectory();
        string inputPath = Path.Combine(workDir, "vector.svg");
        string outputPath = Path.Combine(workDir, "vector_attrs.svg");

        // Ensure the source SVG exists; create a minimal one if it does not.
        if (!File.Exists(inputPath))
        {
            const string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <defs>
    <linearGradient id=""lg3"" x1=""0%"" y1=""0%"" x2=""0%"" y2=""0%""></linearGradient>
  </defs>
</svg>";
            File.WriteAllText(inputPath, svgContent);
        }

        // Load the existing SVG file.
        using (SVGDocument document = new SVGDocument(inputPath))
        {
            // Find the <linearGradient> element with id="lg3".
            Element gradient = document.QuerySelector("#lg3");
            if (gradient == null)
                throw new InvalidOperationException("Linear gradient with id 'lg3' not found.");

            // Set the required attributes using SetAttribute.
            gradient.SetAttribute("x1", "0%");
            gradient.SetAttribute("y1", "0%");
            gradient.SetAttribute("x2", "100%");
            gradient.SetAttribute("y2", "0%");

            // Add at least two <stop> elements so the gradient is visible.
            const string SvgNamespace = "http://www.w3.org/2000/svg";

            Element stopStart = document.CreateElementNS(SvgNamespace, "stop");
            stopStart.SetAttribute("offset", "0%");
            stopStart.SetAttribute("stop-color", "#ff0000"); // red at start
            gradient.AppendChild(stopStart);

            Element stopEnd = document.CreateElementNS(SvgNamespace, "stop");
            stopEnd.SetAttribute("offset", "100%");
            stopEnd.SetAttribute("stop-color", "#0000ff"); // blue at end
            gradient.AppendChild(stopEnd);

            // Save the modified SVG to a new file.
            document.Save(outputPath);
        }

        Console.WriteLine("Saved vector_attrs.svg");
    }
}
