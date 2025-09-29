using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;

namespace underware.MySql
{
    public class MySqlDatabase: Database
    {
        public string DbName { get; set; }

        public MySqlDatabase(string connString)
            : base(connString)
        {
            MySqlConnectionStringBuilder cs = new MySqlConnectionStringBuilder(connString);
            DbName = cs.Database;
        }

        public override IDbConnection GetConnection()
        {
            return new MySqlConnection(base.ConnectionString);
        }

        public override IDataAdapter GetDataAdapter(DbCommandWrapper cmd)
        {
            return new MySqlDataAdapter((MySqlCommand)cmd.Command);
        }

        public override DbCommandWrapper GetStoredProcCommandWrapper(string storedProcedureName)
        {
            return new MySqlCommandWrapper(storedProcedureName, CommandType.StoredProcedure);
        }

        public override DbCommandWrapper GetSqlStringCommandWrapper(string query)
        {
            return new MySqlCommandWrapper(query, CommandType.Text);
        }

        //----------------

        public override bool TestServerConnection(string connString)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(base.ConnectionString);
                conn.Open();
                conn.Close();
                return true;
            }
            catch 
            {
                return false;
            }

        }

        public override bool ExistDatabase(string connString)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void ExecuteSqlScript(string connString, string script, bool useMaster)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void CreateEmptyDatabase(string connString, string name)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
