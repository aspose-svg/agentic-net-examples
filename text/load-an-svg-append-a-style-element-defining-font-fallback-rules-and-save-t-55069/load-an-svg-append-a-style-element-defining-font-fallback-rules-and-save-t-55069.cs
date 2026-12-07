// Task: Load an SVG, append a <style> element defining font fallback rules, and save the modified SVG.

using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Input and output file names (relative to the working directory)
        const string inputFile = "input.svg";
        const string outputFile = "output.svg";

        // SVG namespace URI
        const string SvgNamespace = "http://www.w3.org/2000/svg";

        // Load the existing SVG document
        using (SVGDocument document = new SVGDocument(inputFile))
        {
            // Root <svg> element
            SVGSVGElement svgRoot = document.RootElement;

            // Append a <style> element that defines a font‑family fallback for all <text> elements
            new SVGSVGElementBuilder()
                .AddStyle(s => s.AddRule("text", "font-family: 'MyFont', Arial, sans-serif;"))
                .Build(svgRoot);

            // Add a <text> element that will be styled by the rule above
            SVGTextElement text = (SVGTextElement)document.CreateElementNS(SvgNamespace, "text");
            text.SetAttribute("x", "20");
            text.SetAttribute("y", "50");
            text.TextContent = "Fallback Font Test";
            svgRoot.AppendChild(text);

            // Save the modified SVG
            document.Save(outputFile);
        }

        Console.WriteLine($"Saved {outputFile}");
    }
}
