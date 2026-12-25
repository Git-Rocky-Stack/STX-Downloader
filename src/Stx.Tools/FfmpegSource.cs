using System.Text.RegularExpressions;

namespace Stx.Tools;

/// <summary>
/// The FFmpeg build. It's the GPL variant because device presets need libx264 when no hardware encoder passes,
/// and the LGPL builds leave it out. See docs/THIRD_PARTY.md.
/// The builds' repository moved from BtbN/FFmpeg-Builds to FFmpeg-Builds/FFmpeg-Builds (GitHub redirects the old
/// name, traced 2026-11-07); STX names the new owner, since a redirect lasts only until the old name is taken.
/// The "latest" release there lists only the FFmpeg releases still being built: in 2026-12 it dropped 9.0 for 9.1, and
/// STX 1.2.0, which asked for 9.0 by name, could no longer install FFmpeg. So <see cref="ZipName"/> is a preference,
/// and <see cref="Choose"/> falls back to what is listed.
/// </summary>
public static partial class FfmpegSource
{
    /// <summary>The build STX is tested with. CI and tools/Publish.ps1 read it from here.</summary>
    public const string ZipName = "ffmpeg-n9.1-latest-win64-gpl-9.1.zip";
    public const string Release = "https://github.com/FFmpeg-Builds/FFmpeg-Builds/releases/download/latest/";
    public const string Zip = Release + ZipName;
    public const string Sums = Release + "checksums.sha256";

    /// <summary>
    /// The zip to install, from the release's own checksum list: the build STX is tested with while it is listed, else
    /// the newest FFmpeg release of the same kind, else null. Whichever it is, it has to match the hash beside its name
    /// and pass the self-test before it's used (ToolManager.InstallFromZip).
    /// </summary>
    public static (string Url, string Hash)? Choose(string sums)
    {
        if (Checksums.Find(sums, ZipName) is { } tested) return (Zip, tested);
        return Checksums.Entries(sums)
            .Select(e => (e.Name, e.Hash, Kind: SameKind().Match(e.Name)))
            .Where(e => e.Kind.Success)
            .OrderByDescending(e => Version.Parse(e.Kind.Groups["version"].Value))
            .Select(e => ((string, string)?)(Release + e.Name, e.Hash))
            .FirstOrDefault();
    }

    // A numbered release for 64-bit Windows, GPL, in one piece: not a development, shared-DLL, LGPL or ARM build.
    [GeneratedRegex(@"\Affmpeg-n(?<version>[0-9]{1,4}\.[0-9]{1,4})-latest-win64-gpl-\k<version>\.zip\z")]
    private static partial Regex SameKind();
}
