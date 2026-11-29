namespace IPIC.Application.Abstractions;

public interface IDatabaseStatus
{
    bool IsAvailable { get; }
}
