using ScanbotSDK.MAUI;

namespace ScanbotSdkExample.Maui.Snippets.PdfOperations;

public static class CreateImagesFromPdfSnippet
{
    public static async Task CreateImagesFromPdfAsync(Uri pdfFilePath)
    {
        // Extract the images from the PDF file as image files.
        var imagesResult = await ScanbotSDKMain.PdfImageExtractor.ExtractImageFilesAsync(pdfFilePath);

        if (imagesResult.IsSuccess)
        {
            // Handle the result
        }
    }
}