using ScanbotSDK.MAUI.Core.Image;
using ScanbotSDK.MAUI.Image;

namespace ScanbotSdkExample.Maui.Snippets.ImageRefs;

public class GetImageInfoSnippet
{
    static ImageInfo GetImageInfo(ImageRef imageRef) {
        var imageInfo = imageRef.Info();

        var width = imageInfo.Width;
        var height = imageInfo.Height;
        // byte size of the image when it is fully loaded (non-hibernating) in memory
        var maxByteSize = imageInfo.MaxByteSize;

        return imageInfo;
    }
}