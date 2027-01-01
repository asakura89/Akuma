using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Transactions;
using Akuma.Model;
using Databossy;

namespace Akuma
{
    // the database code from the WinForms MainFormUX: same file, same tables
    public static class TaskStore
    {
        private const String Provider = "System.Data.SQLite";
        private const String Version = "0.1";
        private static readonly String ConnectionString = "DataSource=" + AppDomain.CurrentDomain.BaseDirectory + "history.akm;Version=3;Compress=True;UTF8Encoding=True;Page Size=1024;FailIfMissing=False;Read Only=False;Pooling=True;Max Pool Size=100;";

        public static void Initialize()
        {
            DbProviderFactories.RegisterFactory(Provider, System.Data.SQLite.SQLiteFactory.Instance);

            using (var trx = new TransactionScope())
            using (Database db = Open())
            {
                // NOTE: EXISTS in sqlite return object {long} type and value is case-sensitive
                if (db.QueryScalar<Int64>("SELECT EXISTS (SELECT * FROM sqlite_master WHERE type = 'table' AND name = 'Akuma');") == 0)
                    CreateSchema(db);

                trx.Complete();
            }
        }

        private static void CreateSchema(Database db)
        {
            db.Execute(
                @"CREATE TABLE [Akuma]
                (
                    [Version] VARCHAR(6)
                );

                CREATE TABLE [TaskList]
                (
                    [Id] VARCHAR(40) PRIMARY KEY NOT NULL,
                    [Title] VARCHAR(256) NOT NULL
                );

                CREATE TABLE [Task]
                (
                    [Id] VARCHAR(40) NOT NULL,
                    [ListId] VARCHAR(40) NOT NULL,
                    [Title] VARCHAR(256) NOT NULL,
                    [Start] DATETIME NOT NULL,
                    [Stop] DATETIME NOT NULL,
                    [TotalTime] VARCHAR(200),
                    [Timespan] VARCHAR(200),
                    PRIMARY KEY (Id, ListId)
                );

                INSERT INTO Akuma VALUES (@0);
                INSERT INTO TaskList VALUES ('Home', 'Home')", Version);
        }

        public static List<TaskList> GetLists()
        {
            using (Database db = Open())
                return db.Query<TaskList>("SELECT * FROM TaskList").ToList();
        }

        public static List<Model.Task> GetTasks(String listId)
        {
            using (Database db = Open())
                return db.Query<Model.Task>("SELECT * FROM Task WHERE ListId = @0", listId).ToList();
        }

        public static DataTable GetTaskTable(String listId)
        {
            using (Database db = Open())
                return db.QueryDataTable("SELECT t.*, tl.Title ListTitle FROM Task t JOIN TaskList tl ON t.ListId = tl.[Id] WHERE ListId = @0", listId);
        }

        public static void Save(String listId, String title, DateTime start, DateTime stop, String duration)
        {
            String id = Keywielder.Keywielder.New().AddGUIDString().BuildKey();
            using (Database db = Open())
                db.Execute("INSERT INTO Task VALUES (@0, @1, @2, @3, @4, @5, @6)", id, listId, title, start, stop,
                    duration, String.Format("{0:[h:mm:ss:tt}", start) + "-" + String.Format("{0:h:mm:ss:tt]}", stop));
        }

        private static Database Open()
        {
            return new Database(ConnectionString, Database.ConnectionStringType.ConnectionString, Provider);
        }
    }
}
