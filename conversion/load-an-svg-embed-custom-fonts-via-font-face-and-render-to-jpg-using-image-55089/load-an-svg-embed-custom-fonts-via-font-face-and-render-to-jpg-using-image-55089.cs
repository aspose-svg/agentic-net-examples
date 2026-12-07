// Task: Load an SVG, embed custom fonts via @font-face and render to JPG using ImageSaveOptions; first save
//       the outlined document with SVGSaveOptions.VectorizeText, then render the outlined document to a
//       local JPEG file.

// Program.cs
using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Converters;
using Aspose.Svg.Rendering.Image;
using Color = Aspose.Svg.Drawing.Color;

class Program
{
    static void Main()
    {
        // Paths for input SVG and temporary files
        const string inputSvgPath = "input.svg";
        const string fontFileName = "customfont.ttf";
        const string outlinedSvgPath = "outlined.svg";
        const string outputJpgPath = "output.jpg";

        // ------------------------------------------------------------
        // 1. Load the source SVG document
        // ------------------------------------------------------------
        using var document = new SVGDocument(inputSvgPath);

        // ------------------------------------------------------------
        // 2. Copy a real font file from the system fonts folder
        // ------------------------------------------------------------
        string systemFontPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            "arial.ttf"); // any installed TrueType font

        if (!File.Exists(systemFontPath))
            throw new FileNotFoundException("System font not found.", systemFontPath);

        File.Copy(systemFontPath, fontFileName, overwrite: true);

        // ------------------------------------------------------------
        // 3. Embed the font via @font-face inside a <style> element
        // ------------------------------------------------------------
        byte[] fontBytes = File.ReadAllBytes(fontFileName);
        string fontBase64 = Convert.ToBase64String(fontBytes);
        string fontDataUri = $"data:font/ttf;base64,{fontBase64}";

        // CSS: define the font and a rule for <text> elements
        string css = $@"
@font-face {{
    font-family: 'CustomFont';
    src: url('{fontDataUri}');
}}
text {{
    font-family: 'CustomFont';
    fill: {Color.FromString("navy").ToRgbString()};
    font-size: 24px;
}}";

        // Create <style> element and add it to the document root
        var styleElement = document.CreateElementNS("http://www.w3.org/2000/svg", "style");
        styleElement.TextContent = css;
        document.RootElement.AppendChild(styleElement);

        // ------------------------------------------------------------
        // 4. Add a <text> element that uses the custom font
        // ------------------------------------------------------------
        var textElement = document.CreateElementNS("http://www.w3.org/2000/svg", "text");
        textElement.SetAttribute("x", "10");
        textElement.SetAttribute("y", "50");
        textElement.TextContent = "Hello Custom Font";
        document.RootElement.AppendChild(textElement);

        // ------------------------------------------------------------
        // 5. Save the document with text vectorized (outlined)
        // ------------------------------------------------------------
        var svgSaveOptions = new SVGSaveOptions
        {
            // VectorizeText converts text to path outlines
            VectorizeText = true
        };
        document.Save(outlinedSvgPath, svgSaveOptions);

        // ------------------------------------------------------------
        // 6. Render the outlined SVG to a JPEG image
        // ------------------------------------------------------------
        var imageSaveOptions = new ImageSaveOptions(ImageFormat.Jpeg);
        // Optional: set background color if the SVG has transparency
        imageSaveOptions.BackgroundColor = System.Drawing.Color.White;

        // Load the outlined SVG (now containing only paths)
        using var outlinedDoc = new SVGDocument(outlinedSvgPath);
        Converter.ConvertSVG(outlinedDoc, imageSaveOptions, outputJpgPath);

        Console.WriteLine($"Saved {outputJpgPath}");
    }
}
