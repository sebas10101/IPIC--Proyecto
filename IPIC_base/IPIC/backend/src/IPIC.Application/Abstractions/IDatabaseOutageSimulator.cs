namespace IPIC.Application.Abstractions;

public interface IDatabaseOutageSimulator
{
    void SetAvailable(bool available);
}
