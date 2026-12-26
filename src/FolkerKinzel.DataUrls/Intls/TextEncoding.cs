namespace FolkerKinzel.DataUrls.Intls;

internal static class TextEncoding
{
    internal static Encoding InitThrowingEncoding(int codePage)
        => TextEncodingConverter.GetEncoding(codePage,
                                             EncoderFallback.ExceptionFallback,
                                             DecoderFallback.ExceptionFallback,
                                             true); // Probably future .NET versions won't support all Encodings with BOM.
                                                    // The method should throw if this happens.

    internal static Encoding InitThrowingEncoding(string encodingName)
        => TextEncodingConverter.GetEncoding(encodingName,
                                             EncoderFallback.ExceptionFallback,
                                             DecoderFallback.ExceptionFallback,
                                             true);
}
