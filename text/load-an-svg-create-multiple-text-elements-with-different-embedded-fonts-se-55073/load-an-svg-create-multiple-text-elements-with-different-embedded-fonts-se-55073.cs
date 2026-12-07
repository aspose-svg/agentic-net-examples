// Task: Load an SVG, create multiple text elements with different embedded fonts, set
//       SVGSaveOptions.VectorizeText to true for SVGDocument.Save, and save the composite SVG.

using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Saving;
using Aspose.Svg.Services;

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Prepare font files – copy a couple of system fonts to the work dir
        // -----------------------------------------------------------------
        string fontsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
        string arialSrc = Path.Combine(fontsFolder, "arial.ttf");
        string timesSrc = Path.Combine(fontsFolder, "times.ttf");
        string arialDst = "arial.ttf";
        string timesDst = "times.ttf";

        File.Copy(arialSrc, arialDst, true);
        File.Copy(timesSrc, timesDst, true);

        // -----------------------------------------------------------------
        // 2. Configure Aspose.SVG to look for fonts in the system fonts folder
        // -----------------------------------------------------------------
        var cfg = new Configuration();
        cfg.GetService<IUserAgentService>()
           .FontsSettings
           .SetFontsLookupFolder(fontsFolder);

        // -----------------------------------------------------------------
        // 3. Load the base SVG document (input.svg) with the configuration
        // -----------------------------------------------------------------
        using (SVGDocument document = new SVGDocument("input.svg", cfg))
        {
            // -----------------------------------------------------------------
            // 4. Embed the fonts using @font-face rules inside a <style> element
            // -----------------------------------------------------------------
            var style = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
            style.TextContent =
                "@font-face { font-family: 'MyArial'; src: url('arial.ttf'); } " +
                "@font-face { font-family: 'MyTimes'; src: url('times.ttf'); }";
            document.RootElement.AppendChild(style);

            // -----------------------------------------------------------------
            // 5. Create first text element using the first embedded font
            // -----------------------------------------------------------------
            var text1 = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
            text1.SetAttribute("x", "10");
            text1.SetAttribute("y", "50");
            // Fallback to an installed font so vectorization can resolve it
            text1.SetAttribute("font-family", "MyArial, Arial");
            text1.SetAttribute("font-size", "24");
            text1.SetAttribute("fill", "black");
            text1.TextContent = "Hello Arial";
            document.RootElement.AppendChild(text1);

            // -----------------------------------------------------------------
            // 6. Create second text element using the second embedded font
            // -----------------------------------------------------------------
            var text2 = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
            text2.SetAttribute("x", "10");
            text2.SetAttribute("y", "100");
            // Fallback to an installed font so vectorization can resolve it
            text2.SetAttribute("font-family", "MyTimes, 'Times New Roman'");
            text2.SetAttribute("font-size", "24");
            text2.SetAttribute("fill", "black");
            text2.TextContent = "Hello Times";
            document.RootElement.AppendChild(text2);

            // -----------------------------------------------------------------
            // 7. Set SVGSaveOptions to vectorize text and save the composite SVG
            // -----------------------------------------------------------------
            var saveOptions = new SVGSaveOptions { VectorizeText = true };
            document.Save("output.svg", saveOptions);
        }

        Console.WriteLine("Saved output.svg");
    }
}
