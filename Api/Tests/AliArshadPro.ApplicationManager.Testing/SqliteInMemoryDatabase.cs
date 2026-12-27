using Microsoft.Data.Sqlite;

namespace AliArshadPro.ApplicationManager.Testing;

public sealed class SqliteInMemoryDatabase : IDisposable
{
    public SqliteConnection Connection { get; }

    public SqliteInMemoryDatabase()
    {
        Connection = new SqliteConnection("DataSource=:memory:");
        Connection.Open();
    }

    public void Dispose()
    {
        Connection.Dispose();
    }
}
