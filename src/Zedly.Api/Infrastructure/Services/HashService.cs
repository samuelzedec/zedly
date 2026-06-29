using HashidsNet;
using Microsoft.Extensions.Options;
using Zedly.Api.Shared.Options;
using Zedly.Api.Shared.Services;

namespace Zedly.Api.Infrastructure.Services;

internal sealed class HashService(IOptions<HashIdsOptions> options)
    : IHashService
{
    private readonly Hashids _hashids = new(
        salt: options.Value.Salt,
        minHashLength: options.Value.MinHashLength
    );

    public string Encode(long value)
        => _hashids.EncodeLong(value);

    public long Decode(string value)
        => _hashids.DecodeLong(value).First();
}