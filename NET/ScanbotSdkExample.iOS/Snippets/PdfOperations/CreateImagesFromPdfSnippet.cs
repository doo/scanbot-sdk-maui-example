using ScanbotSDK.iOS;

namespace ScanbotSdkExample.iOS.Snippets.PdfOperations;

public static class CreateImagesFromPdfSnippet
{
    public static void CreateImagesFromPdf(NSUrl pdfUrl, float compression)
    {
        // Create an instance of the PDF page extractor.
        var pageExtractor = new SBSDKPDFImageExtractor(2.0f);
        
        // Output directory, where you want to extract the images. 
        var outputDir = "Some output folder";

        // Extract the pages from the PDF as image files into the output directory and return an array of their file URLs.
        var imageUrls = pageExtractor.ExtractFromPDF(pdfUrl, compression, new NSUrl(outputDir), null);
    }
}