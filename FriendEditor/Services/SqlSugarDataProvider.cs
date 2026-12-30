using FriendEditor.Models;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace FriendEditor.Services
{
    public class SqlSugarDataProvider : IDataProvider
    {
        #region Constants

        public const string FileName = "Friends.db";

        #endregion Constants

        #region Constructors

        public SqlSugarDataProvider()
        {
            DataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, FileName);

            SQLiteConnectionStringBuilder builder = new SQLiteConnectionStringBuilder();
            builder.DataSource = DataPath;
            ConnectionString = builder.ToString();

            if (!File.Exists(DataPath))
            {
                SQLiteConnection.CreateFile(DataPath);
            }

            using (SqlSugarClient db = CreateDb())
            {
                if (!db.DbMaintenance.IsAnyTable("Friend", false))
                {
                    string sqlCreateTable = @"CREATE TABLE Friend(
Id varchar(40) Primary Key,
Name varchar(20) Not Null,
Email varchar(20),
IsDeveloper bool,
BirthDate date)";

                    db.Ado.ExecuteCommand(sqlCreateTable);
                }
            }
        }

        #endregion Constructors

        #region Properties

        public string DataPath { get; private set; }

        protected string ConnectionString { get; set; }

        #endregion Properties

        #region Methods

        public bool Delete(IFriend friend)
        {
            using (SqlSugarClient db = CreateDb())
            {
                return db.Deleteable<Friend>().Where(f => f.Id == friend.Id).ExecuteCommand() > 0;
            }
        }

        public List<IFriend> GetAllFriends()
        {
            using (SqlSugarClient db = CreateDb())
            {
                return db.Queryable<Friend>().ToList().Cast<IFriend>().ToList();
            }
        }

        public IFriend GetFriendById(string id)
        {
            using (SqlSugarClient db = CreateDb())
            {
                return db.Queryable<Friend>().First(f => f.Id == id);
            }
        }

        public bool Insert(IFriend friend)
        {
            using (SqlSugarClient db = CreateDb())
            {
                return db.Insertable(ToFriend(friend)).ExecuteCommand() > 0;
            }
        }

        public bool Update(IFriend friend)
        {
            using (SqlSugarClient db = CreateDb())
            {
                Friend entity = ToFriend(friend);
                return db.Updateable(entity).Where(f => f.Id == entity.Id).ExecuteCommand() > 0;
            }
        }

        private SqlSugarClient CreateDb()
        {
            return new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = ConnectionString,
                DbType = DbType.Sqlite,
                IsAutoCloseConnection = true
            });
        }

        private static Friend ToFriend(IFriend friend)
        {
            Friend entity = friend as Friend;
            if (entity != null)
            {
                return entity;
            }

            return new Friend
            {
                Id = friend.Id,
                Name = friend.Name,
                Email = friend.Email,
                IsDeveloper = friend.IsDeveloper,
                BirthDate = friend.BirthDate
            };
        }

        #endregion Methods
    }
}
