using Ledger.Domain;
namespace Ledger.Tests;

public class FakeAuditLog : IAuditLog
{
    public List<string> Lines { get; } = new List<string>();

    public void Write(string auditLog)
    {
        Lines.Add(auditLog);
    }
}