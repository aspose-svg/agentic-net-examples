// Task: Load an SVG, configure font fallback in a <style> element and render to PDF; first save the outlined
//       document with SVGSaveOptions.VectorizeText, then render the outlined document to a local PDF file.

using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Pdf;

class Program
{
    static void Main()
    {
        // Load the source SVG file.
        using SVGDocument svgDoc = new SVGDocument("input.svg");

        // Create a <style> element that defines a font‑family fallback.
        // The CSS rule applies to all <text> elements.
        var styleElement = svgDoc.CreateElementNS("http://www.w3.org/2000/svg", "style");
        styleElement.TextContent = "text { font-family: 'NonExistentFont', 'Arial', sans-serif; }";

        // Append the <style> element to the root <svg>.
        svgDoc.DocumentElement.AppendChild(styleElement);

        // Save the document with text converted to vector paths.
        var svgSaveOptions = new SVGSaveOptions
        {
            VectorizeText = true   // Replace text elements with path outlines.
        };
        svgDoc.Save("outlined.svg", svgSaveOptions);
        Console.WriteLine("Saved outlined.svg");

        // Load the outlined SVG (now containing only paths).
        using SVGDocument outlinedDoc = new SVGDocument("outlined.svg");

        // Render the outlined SVG to a PDF file.
        using var pdfDevice = new PdfDevice("output.pdf");
        using var renderer = new SvgRenderer();
        renderer.Render(pdfDevice, outlinedDoc);
        Console.WriteLine("Saved output.pdf");
    }
}
