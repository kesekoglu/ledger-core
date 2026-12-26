using System;
using System.Collections.Generic;
using System.Text;

namespace Ledger.Domain
{
    public class FileAuditLog : IAuditLog, IDisposable
    {
        StreamWriter _writer;

        public FileAuditLog(String path)
        {
            var writer = new StreamWriter(path, append: true);
            _writer = writer;
        }

        public void Write(string auditLog)
        {
            _writer.WriteLine(auditLog);
        }

        public void Dispose()
        {
            _writer.Dispose();
        }
    }
}
