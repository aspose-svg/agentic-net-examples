// Task: Load an SVG, apply a drop shadow filter to vectorized text, set SVGSaveOptions.VectorizeText to true
//       for SVGDocument.Save, and save the shadowed SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load the SVG that contains text (text.svg is present in the working directory)
        using SVGDocument document = new SVGDocument("text.svg");

        // -----------------------------------------------------------------
        // Create a <defs> element (if not already present) and add a filter
        // -----------------------------------------------------------------
        // Create <defs>
        SVGElement defs = (SVGElement)document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
        document.RootElement.AppendChild(defs);

        // Create <filter> with an id
        SVGFilterElement filter = (SVGFilterElement)document.CreateElementNS("http://www.w3.org/2000/svg", "filter");
        filter.SetAttribute("id", "dropShadow");
        // Define filter region (optional, using default values works as well)
        filter.SetAttribute("x", "-20%");
        filter.SetAttribute("y", "-20%");
        filter.SetAttribute("width", "140%");
        filter.SetAttribute("height", "140%");
        defs.AppendChild(filter);

        // Create <feDropShadow> primitive
        SVGFEDropShadowElement feDrop = (SVGFEDropShadowElement)document.CreateElementNS("http://www.w3.org/2000/svg", "feDropShadow");
        // Set offset and blur radius
        feDrop.SetAttribute("dx", "2");
        feDrop.SetAttribute("dy", "2");
        feDrop.SetStdDeviation(2f, 2f); // blur radius
        // Optional colour of the shadow
        feDrop.SetAttribute("flood-color", "rgba(0,0,0,0.5)");
        filter.AppendChild(feDrop);

        // ---------------------------------------------------------------
        // Apply the filter to the text element that we want to vectorize
        // ---------------------------------------------------------------
        // The sample text.svg contains a <text id="title"> element
        SVGTextElement textElement = document.GetElementById("title") as SVGTextElement;
        if (textElement == null)
            throw new InvalidOperationException("Text element with id 'title' not found.");

        // Reference the filter we just created
        textElement.SetAttribute("filter", "url(#dropShadow)");

        // ---------------------------------------------------------------
        // Save the document with text vectorization enabled
        // ---------------------------------------------------------------
        SVGSaveOptions saveOptions = new SVGSaveOptions
        {
            VectorizeText = true
        };

        string outputPath = "output.svg";
        document.Save(outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
