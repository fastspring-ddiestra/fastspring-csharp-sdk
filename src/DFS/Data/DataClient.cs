using DFS.Core;

namespace DFS.Data;

public partial class DataClient : IDataClient
{
    private readonly RawClient _client;

    internal DataClient(RawClient client)
    {
        _client = client;
        V1 = new V1Client(_client);
    }

    public IV1Client V1 { get; }
}
