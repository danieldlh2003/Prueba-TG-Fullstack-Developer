namespace ProductionTracking.Application.Interfaces.Services;

public interface IQrCodeService
{
    byte[] GeneratePng(string payload, int pixelsPerModule = 8);
}
