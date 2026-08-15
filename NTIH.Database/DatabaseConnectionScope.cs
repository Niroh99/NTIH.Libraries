using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace NTIH.Database
{
    public class ConnectionScope : IDisposable
    {
        private readonly DatabaseConnection _owner;
        private SqliteTransaction _transaction;

        internal ConnectionScope(DatabaseConnection owner)
        {
            _owner = owner;
            _owner.SqlConnection.Open();
            _transaction = _owner.SqlConnection.BeginTransaction();
        }

        public async Task Commit()
        {
            await _transaction.CommitAsync();
            _transaction.Dispose();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Rollback();
            _transaction?.Dispose();
            _owner.SqlConnection.Close();
        }
    }
}
