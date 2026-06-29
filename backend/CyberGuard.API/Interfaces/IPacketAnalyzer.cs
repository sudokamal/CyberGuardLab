namespace CyberGuard.API.Interfaces
{
    public interface IPacketAnalyzer
    {
        Task<string> AnalyzeAsync(string pcapFilePath, int scanJobId);
    }
}
