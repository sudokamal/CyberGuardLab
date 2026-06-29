namespace CyberGuard.API.Interfaces
{
    public interface IPortScanner
    {
        Task<string> ScanAsync(string host, int scanJobId);
    }
}
