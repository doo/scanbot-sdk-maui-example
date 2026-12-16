using ScanbotSDK.MAUI.Document;
using ScanbotSDK.MAUI;
using ScanbotSDK.MAUI.Core.Document;
using ScanbotSDK.MAUI.Image;

namespace ScanbotSdkExample.Maui.Snippets.DocumentScanner;

public static class DocumentOperationSnippets
{
    // @Tag("Page access from storage")
    static async Task CreateScannedDocumentAsync(ImageRef[] images)
    {
        var configuration = new CreateDocumentOptions
        {
            // Detect the document on each image when adding it.
            // Each image is added as an individual page (IPage) of the IScannedDocument object.
            DocumentDetection = true
        };
        
        // Create a new document from the images.
        var scannedDocument = await ScanbotSDKMain.Document.CreateDocumentFromImagesAsync(images, configuration);
    }

    static void LoadDocument(string documentUuid)
    {
        var loadedDocument = ScanbotSDKMain.Document.LoadDocument(documentUuid);
    }

    static void StoredDocumentUuids()
    {
        var documentUuids = ScanbotSDKMain.Document.StoredDocumentUuids();
    }

    static void ReorderDocumentPages(string documentUuid)
    {
        var result = ScanbotSDKMain.Document.LoadDocument(documentUuid);
        if (!result.IsSuccess)
        {
            // access the returned exception with `result.Error`
            return;
        }
        
        var sourceIndex = result.Value.PageCount - 1;

        // create destination index.
        var destinationIndex = 0;

        // Reorder images in the scanned document.
        result.Value.MovePage(sourceIndex, destinationIndex);
    }

    static async Task RemoveAllPagesFromDocument(string documentUuid)
    {
        var result = ScanbotSDKMain.Document.LoadDocument(documentUuid);
        if (!result.IsSuccess)
        {
            // access the returned exception with `result.Error`
            return;
        }
        await result.Value.RemoveAllPagesAsync();
    }

    static async Task DeleteDocumentAsync(string documentUuid)
    {
        await ScanbotSDKMain.Document.DeleteDocumentAsync(documentUuid);
        
        // or -- When working with the existing document object.
        // IScannedDocument document = null; 
        // await document?.DeleteDocumentAsync();
    }

    static async Task DeleteAllDocumentsAsync()
    {
        await ScanbotSDKMain.Document.DeleteAllDocumentsAsync();
    }
    // @EndTag("Page access from storage")
}