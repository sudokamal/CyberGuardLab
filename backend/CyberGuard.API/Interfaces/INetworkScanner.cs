namespace CyberGuard.API.Interfaces
{
    public interface INetworkScanner
    {
        Task<string> ScanAsync(string subnet, int scanJobId);
    }
}
