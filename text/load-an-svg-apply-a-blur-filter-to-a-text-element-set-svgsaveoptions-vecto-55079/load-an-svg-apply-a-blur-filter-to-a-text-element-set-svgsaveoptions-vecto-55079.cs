// Task: Load an SVG, apply a blur filter to a text element, set SVGSaveOptions.VectorizeText to true for
//       SVGDocument.Save, and save the filtered SVG.

// Program.cs
using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Filters;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // Prepare a configuration that points to the system fonts folder.
        using var cfg = new Configuration();
        cfg.GetService<IUserAgentService>()
           .FontsSettings
           .SetFontsLookupFolder(Environment.GetFolderPath(Environment.SpecialFolder.Fonts));

        // Load the SVG that contains a text element (text.svg is present in the sandbox).
        using SVGDocument document = new SVGDocument("text.svg", cfg);

        // -----------------------------------------------------------------
        // 1. Create a Gaussian blur filter and add it to <defs>.
        // -----------------------------------------------------------------
        // Ensure a <defs> element exists.
        var defs = document.CreateElementNS("http://www.w3.org/2000/svg", "defs");
        document.RootElement.AppendChild(defs);

        // <filter id="blurFilter" x="-20%" y="-20%" width="140%" height="140%">
        var filter = document.CreateElementNS("http://www.w3.org/2000/svg", "filter") as SVGFilterElement;
        filter.SetAttribute("id", "blurFilter");
        filter.SetAttribute("x", "-20%");
        filter.SetAttribute("y", "-20%");
        filter.SetAttribute("width", "140%");
        filter.SetAttribute("height", "140%");

        // <feGaussianBlur stdDeviation="5 5" />
        var feBlur = document.CreateElementNS("http://www.w3.org/2000/svg", "feGaussianBlur") as SVGFEGaussianBlurElement;
        feBlur.SetStdDeviation(5, 5);

        // Assemble the filter.
        filter.AppendChild(feBlur);
        defs.AppendChild(filter);

        // -----------------------------------------------------------------
        // 2. Apply the filter to a text element.
        // -----------------------------------------------------------------
        // The sample SVG contains a <text id="title"> element.
        var title = document.GetElementById("title") as SVGTextElement;
        if (title == null)
            throw new InvalidOperationException("Text element with id 'title' not found.");

        // Apply the blur filter.
        title.SetAttribute("filter", "url(#blurFilter)");

        // -----------------------------------------------------------------
        // 3. Save the document with text vectorization enabled.
        // -----------------------------------------------------------------
        var saveOptions = new SVGSaveOptions { VectorizeText = true };
        string outputPath = "output.svg";
        document.Save(outputPath, saveOptions);

        Console.WriteLine($"Saved {outputPath}");
    }
}
