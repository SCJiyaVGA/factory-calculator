using System.Buffers.Binary;
using System.IO.Compression;

namespace FactoryCalculator.PixelTests;

// Written by Claude (pixel tests). A screenshot as a grid of pixels, so a test can ask "which colour is at (x, y)?".
// The browser gives a screenshot as a PNG file. This class unpacks it (8 bits per colour, with or without alpha,
// which is what a browser screenshot always is), without an extra package.
public sealed class Picture
{
    private readonly byte[] pixels;
    private readonly int bytesPerPixel;

    public int Width { get; }
    public int Height { get; }

    private Picture(int width, int height, int bytesPerPixel, byte[] pixels)
    {
        Width = width;
        Height = height;
        this.bytesPerPixel = bytesPerPixel;
        this.pixels = pixels;
    }

    // true when the pixel at (x, y) has this colour (each of red, green and blue at most 2 away).
    public bool Is(int x, int y, Rgb colour)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return false;
        }
        var start = (y * Width + x) * bytesPerPixel;
        return Math.Abs(pixels[start] - colour.Red) <= 2
            && Math.Abs(pixels[start + 1] - colour.Green) <= 2
            && Math.Abs(pixels[start + 2] - colour.Blue) <= 2;
    }

    // The colour of the pixel at (x, y). Outside the picture it is black.
    public Rgb At(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return new Rgb(0, 0, 0);
        }
        var start = (y * Width + x) * bytesPerPixel;
        return new Rgb(pixels[start], pixels[start + 1], pixels[start + 2]);
    }

    public static Picture FromPng(byte[] png)
    {
        // A PNG file is 8 start bytes, then parts: length (4 bytes), name (4 bytes), data, check sum (4 bytes).
        int width = 0, height = 0, bytesPerPixel = 0;
        using var packed = new MemoryStream();
        var position = 8;
        while (position < png.Length)
        {
            var length = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(position));
            var name = System.Text.Encoding.ASCII.GetString(png, position + 4, 4);
            var data = png.AsSpan(position + 8, length);
            if (name == "IHDR")
            {
                width = BinaryPrimitives.ReadInt32BigEndian(data);
                height = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
                int bitDepth = data[8], colourType = data[9], interlace = data[12];
                if (bitDepth != 8 || (colourType != 2 && colourType != 6) || interlace != 0)
                {
                    throw new NotSupportedException($"This kind of PNG is not supported (bit depth {bitDepth}, colour type {colourType}, interlace {interlace}).");
                }
                bytesPerPixel = colourType == 2 ? 3 : 4;
            }
            else if (name == "IDAT")
            {
                packed.Write(data);
            }
            position += 12 + length;
        }

        // The pixel data is zipped. Unzipped, every row is 1 filter byte and then the bytes of its pixels.
        packed.Position = 0;
        var rowLength = width * bytesPerPixel;
        var rows = new byte[height * (rowLength + 1)];
        using (var unzip = new ZLibStream(packed, CompressionMode.Decompress))
        {
            unzip.ReadExactly(rows);
        }

        // Every row is saved as the difference to the pixel on the left and the row above (the "filter"). Undo that.
        var pixels = new byte[height * rowLength];
        for (var y = 0; y < height; y++)
        {
            var filter = rows[y * (rowLength + 1)];
            var source = y * (rowLength + 1) + 1;
            var target = y * rowLength;
            for (var i = 0; i < rowLength; i++)
            {
                int left = i >= bytesPerPixel ? pixels[target + i - bytesPerPixel] : 0;
                int above = y > 0 ? pixels[target + i - rowLength] : 0;
                int aboveLeft = y > 0 && i >= bytesPerPixel ? pixels[target + i - rowLength - bytesPerPixel] : 0;
                var add = filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => above,
                    3 => (left + above) / 2,
                    4 => Paeth(left, above, aboveLeft),
                    _ => throw new NotSupportedException($"PNG filter {filter} is not known.")
                };
                pixels[target + i] = (byte)(rows[source + i] + add);
            }
        }
        return new Picture(width, height, bytesPerPixel, pixels);
    }

    // The PNG "Paeth" filter: of left, above and above-left, take the one closest to left + above - aboveLeft.
    private static int Paeth(int left, int above, int aboveLeft)
    {
        var guess = left + above - aboveLeft;
        int toLeft = Math.Abs(guess - left), toAbove = Math.Abs(guess - above), toAboveLeft = Math.Abs(guess - aboveLeft);
        if (toLeft <= toAbove && toLeft <= toAboveLeft)
        {
            return left;
        }
        return toAbove <= toAboveLeft ? above : aboveLeft;
    }
}

// A colour as red, green and blue (0 to 255).
public record Rgb(int Red, int Green, int Blue);
