namespace Front.UnitTests.Fakes;

public sealed class FakeHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public string? LastClientName { get; private set; }

    public HttpClient CreateClient(string name)
    {
        LastClientName = name;
        return new HttpClient(handler, disposeHandler: false)
        {
            BaseAddress = new Uri("http://gateway/")
        };
    }
}
