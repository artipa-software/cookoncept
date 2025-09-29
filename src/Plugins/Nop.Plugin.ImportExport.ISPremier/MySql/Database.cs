using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Diagnostics;

namespace underware.MySql
{
    public delegate void CommandEventHandler(object Sender, CommandEventArgs e);

    public abstract class Database
    {
        public event CommandEventHandler CommandExecute;

        private string _connString;

        public static Database GetDatabase(Type type, string connString)
        {
            return (Database)Activator.CreateInstance(type, new object[] { connString });
        }

        private Database() { }

        protected virtual void OnCommandExecute(CommandEventArgs e)
        {
            if (CommandExecute != null)
            {
                // Invokes the delegates. 
                CommandExecute(this, e);
            }
        }

        public Database(string connString)
        {
            _connString = connString;
        }

        protected string ConnectionString
        {
            get { return _connString; }
            set { _connString = value; }
        }

        public abstract DbCommandWrapper GetStoredProcCommandWrapper(string storedProcedureName);
        public abstract DbCommandWrapper GetSqlStringCommandWrapper(string query);
        public abstract IDbConnection GetConnection();
        public abstract IDataAdapter GetDataAdapter(DbCommandWrapper command);
        public abstract bool TestServerConnection(string connString);
        public abstract bool ExistDatabase(string connString);
        public abstract void ExecuteSqlScript(string connString, string script, bool useMaster);
        public abstract void CreateEmptyDatabase(string connString, string name);        

        protected IDbConnection OpenConnection()
        {
            IDbConnection connection = GetConnection();
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                throw;
            }
        }

        public IDbTransaction StartTransaction()
        {
            IDbConnection connection = OpenConnection();

            return connection.BeginTransaction();
            
        }

        public void CommitTransaction(IDbTransaction tran)
        {
            tran.Commit();

            if(tran.Connection != null && tran.Connection.State == ConnectionState.Open)
                tran.Connection.Close(); 
            //conn.Close(); 
        }

        public virtual DataReaderWrapper ExecuteReader(DbCommandWrapper command)
        {
            OnCommandExecute(new CommandEventArgs(command));

            IDbConnection connection = OpenConnection();
            command.Command.Connection = connection;

            try
            {
                return new DataReaderWrapper(command.Command.ExecuteReader(CommandBehavior.CloseConnection));
            }
            catch
            {
                connection.Close();
                throw;
            }
        }

        public virtual DataTable ExecuteDataTable(DbCommandWrapper command)
        {
            OnCommandExecute(new CommandEventArgs(command));

            IDbConnection connection = GetConnection();
            command.Command.Connection = connection;

            DataSet ds = new DataSet();
            IDataAdapter adapter = GetDataAdapter(command);
            adapter.Fill(ds);

            if (ds.Tables.Count == 0)
            {
                throw new Exception("DataSet does not contain DataTable!");
            }
            else
            {
                return ds.Tables[0];
            }
        }

        public void ExecuteNonQuery(DbCommandWrapper command, IDbTransaction tran)
        {
            OnCommandExecute(new CommandEventArgs(command));

            command.Command.Connection = tran.Connection;
            command.Command.Transaction = tran;

            command.Command.ExecuteNonQuery();


            //connection.Close();
        }

        public void ExecuteNonQuery(DbCommandWrapper command)
        {
            OnCommandExecute(new CommandEventArgs(command));

            IDbConnection connection = OpenConnection();
            command.Command.Connection = connection;

            command.Command.ExecuteNonQuery();

            
            connection.Close();
        }

        public void ExecuteNonQuery(string query)
        {
            using (IDbConnection connection = OpenConnection())
            {

                using (DbCommandWrapper command = GetSqlStringCommandWrapper(query))
                {
                    OnCommandExecute(new CommandEventArgs(command));
                    command.Command.Connection = connection;

                    command.Command.ExecuteNonQuery();
                }

                connection.Close();
            }
        }

        public object ExecuteScalar(DbCommandWrapper command)
        {
            OnCommandExecute(new CommandEventArgs(command));

            IDbConnection connection = OpenConnection();
            command.Command.Connection = connection;

            return command.Command.ExecuteScalar();
        }

        public object ExecuteScalar(string query)
        {
            using (IDbConnection connection = OpenConnection())
            {
                using (DbCommandWrapper command = GetSqlStringCommandWrapper(query))
                {
                    OnCommandExecute(new CommandEventArgs(command));


                    command.Command.Connection = connection;

                    return command.Command.ExecuteScalar();
                }
            }
        }

        public bool ExistsRecord(string table, string key, string value)
        {
            string query = String.Format("SELECT * FROM {0} WHERE {1}={2} LIMIT 1", table, key, value);

            using (DbCommandWrapper cmd = GetSqlStringCommandWrapper(query))
            {
                using (DataReaderWrapper dr = ExecuteReader(cmd))
                {
                    return dr.Read();
                }
            }
        }

    }
}
