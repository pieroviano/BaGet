using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace BaGet.Tests;

/// <summary>
/// The files of another provider, never watched. <c>asp-append-version</c> watches the web root from inside a request; on Linux the
/// watcher's thread captures that request's execution context, which keeps the whole test host alive.
/// </summary>
internal sealed class UnwatchedFileProvider(IFileProvider inner) : IFileProvider
{
    public IDirectoryContents GetDirectoryContents(string subpath) => inner.GetDirectoryContents(subpath);

    public IFileInfo GetFileInfo(string subpath) => inner.GetFileInfo(subpath);

    public IChangeToken Watch(string filter) => NullChangeToken.Singleton;
}
