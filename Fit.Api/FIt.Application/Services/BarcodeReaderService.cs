using FIt.Application.Interfaces;
using System.Drawing;
using ZXing.Common;
using ZXing.Windows.Compatibility;
namespace Fit.Infrastructure.Services;

public class BarcodeReaderService : IBarcodeReaderService
{
    public Task<(string barcode, string format)?> ReadAsync(
        Stream imageStream,
        CancellationToken ct = default)
    {
        using var image = Image.FromStream(imageStream);
        using var bitmap = new Bitmap(image);

        var reader = new BarcodeReader
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = true
            }
        };

        var result = reader.Decode(bitmap);

        if (result is null)
            return Task.FromResult<(string, string)?>(null);

        return Task.FromResult<(string, string)?>((result.Text, result.BarcodeFormat.ToString()));
    }
}
