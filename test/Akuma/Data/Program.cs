using System;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Transactions;
using Akuma.Model;
using Databossy;

// Runs Akuma's own Databossy.cs on Linux against the possible SQLite packages.
const String SystemData = "System.Data.SQLite";
const String Microsoft = "Microsoft.Data.Sqlite";
const String OldConnectionString = "DataSource=history.akm;Version=3;Compress=True;UTF8Encoding=True;Page Size=1024;FailIfMissing=False;Read Only=False;Pooling=True;Max Pool Size=100;";
Int32 unexpected = 0;

File.Delete("history.akm");
Check("provider is unknown until registered", false, () => DbProviderFactories.GetFactory(SystemData));
#if NO_NATIVE
Check("System.Data.SQLite without a native library", false, () => DbProviderFactories.RegisterFactory(SystemData, System.Data.SQLite.SQLiteFactory.Instance));
#else
DbProviderFactories.RegisterFactory(SystemData, System.Data.SQLite.SQLiteFactory.Instance);
DbProviderFactories.RegisterFactory(Microsoft, global::Microsoft.Data.Sqlite.SqliteFactory.Instance);

Check("System.Data.SQLite: schema inside TransactionScope", true, () =>
{
    using var trx = new TransactionScope();
    using var db = Open(SystemData, OldConnectionString);
    db.Execute("CREATE TABLE [TaskList] ([Id] VARCHAR(40) PRIMARY KEY NOT NULL, [Title] VARCHAR(256) NOT NULL); INSERT INTO TaskList VALUES (@0, @1)", "Home", "Home");
    trx.Complete();
});
Check("System.Data.SQLite: read rows", true, () => ReadOneList(SystemData, OldConnectionString));
Check("Microsoft.Data.Sqlite: old connection string", false, () => Open(Microsoft, OldConnectionString).Dispose());
Check("Microsoft.Data.Sqlite: open the same file", true, () => Open(Microsoft, "Data Source=history.akm").Dispose());
Check("Microsoft.Data.Sqlite: read rows (needs a DataAdapter)", false, () => ReadOneList(Microsoft, "Data Source=history.akm"));
#endif
Console.WriteLine(unexpected == 0 ? "all as expected" : unexpected + " unexpected");
return unexpected;

static Database Open(String provider, String connectionString) => new(connectionString, Database.ConnectionStringType.ConnectionString, provider);

static void ReadOneList(String provider, String connectionString)
{
    using var db = Open(provider, connectionString);
    if (db.Query<TaskList>("SELECT * FROM TaskList").Count() != 1)
        throw new Exception("expected one list");
}

void Check(String name, Boolean shouldWork, Action action)
{
    String error = null;
    try { action(); }
    catch (Exception ex) { error = ex.GetBaseException().GetType().Name + ": " + ex.GetBaseException().Message.Split('\n')[0]; }

    Boolean asExpected = error == null == shouldWork;
    if (!asExpected) unexpected++;
    Console.WriteLine((asExpected ? "ok   " : "BAD  ") + name + " -> " + (error ?? "works"));
}
