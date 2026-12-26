using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public interface IAuditLog
    {
        void Write(string auditLog);
    }
}
