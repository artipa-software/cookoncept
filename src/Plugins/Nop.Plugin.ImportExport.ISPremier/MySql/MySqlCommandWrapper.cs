using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using MySql.Data.MySqlClient;

namespace underware.MySql
{
    public class MySqlCommandWrapper: DbCommandWrapper 
    {
        private MySqlCommand _command;
        private int _rowsAffected;

        internal MySqlCommandWrapper(string commandText, CommandType commandType)
        {
            _command = CreateCommand(commandText, commandType);
        }

        public override IDbCommand Command
        {
            get { return _command; }
        }

        public override int CommandTimeout
        {
            get { return _command.CommandTimeout; }
            set { _command.CommandTimeout = value; }
        }

        public override int RowsAffected
        {
            get { return _rowsAffected; }
            set { _rowsAffected = value; }
        }

        public override void AddParameter(string name, DbType type, ParameterDirection direction, object val)
        {
            MySqlParameter param = CreateParameter(name, type, direction, val);
            _command.Parameters.Add(param);
        }

        public override void AddParameter(string name, DbType type, int size, ParameterDirection direction, object val)
        {
            MySqlParameter param = CreateParameter(name, type, direction, val);
            param.Size = size;
            _command.Parameters.Add(param);
        }

        public override void AddParameter(string name, DbType type, object val)
        {
            MySqlParameter param = CreateParameter(name, type, ParameterDirection.Input, val);
            _command.Parameters.Add(param);
        }

        public override void AddParameter(string name, DbType type, int size, object val)
        {
            MySqlParameter param = CreateParameter(name, type, ParameterDirection.Input, val);
            param.Size = size;
            _command.Parameters.Add(param);
        }

        public override void AddReturnValue()
        {
            MySqlParameter param = new MySqlParameter("RETURN_VALUE", DbType.Int32);
            param.Direction = ParameterDirection.ReturnValue;
            _command.Parameters.Add(param);
        }

        public override int GetReturnValue()
        {
            return (int)_command.Parameters["RETURN_VALUE"].Value;
        }

        public override void Dispose()
        {
            _command.Dispose();
        }

        private static MySqlCommand CreateCommand(string commandText, CommandType commandType)
        {
            MySqlCommand newCommand = new MySqlCommand();
            newCommand.CommandText = commandText;
            newCommand.CommandType = commandType;

            return newCommand;
        }

        private MySqlParameter CreateParameter(string name, DbType type, ParameterDirection direction, object value)
        {
            MySqlParameter param = _command.CreateParameter();
            param.ParameterName = name;

            param.DbType = type;
            
            param.Direction = direction;
            param.Value = (value == null) ? DBNull.Value : value;

            return param;
        }

        public override object GetParameterValue(string name)
        {
            return _command.Parameters[name].Value;
        }
    }
}
