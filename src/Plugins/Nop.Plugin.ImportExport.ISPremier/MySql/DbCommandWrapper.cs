using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace underware.MySql
{
    public abstract class DbCommandWrapper : MarshalByRefObject, IDisposable
    {
        public abstract IDbCommand Command { get; }
        public abstract int RowsAffected { get; set; }
        public abstract int CommandTimeout { get; set; }

        public abstract void AddParameter(string name, DbType type, ParameterDirection direction, object val);
        public abstract void AddParameter(string name, DbType type, int size, ParameterDirection direction, object val);
        public abstract void AddParameter(string name, DbType type, object val);
        public abstract void AddParameter(string name, DbType type, int size, object val);
        public abstract void AddReturnValue();
        public abstract int GetReturnValue();
        public abstract object GetParameterValue(string name);
        public abstract void Dispose();

        public override string ToString()
        {
            StringBuilder declaration = new StringBuilder(); 
            StringBuilder text = new StringBuilder();
            StringBuilder output = new StringBuilder();

            string[] args = new string[Command.Parameters.Count];

            int i = 0;
            foreach (IDataParameter param in Command.Parameters)
            {
                if (param.Direction == ParameterDirection.Output)
                {
                    //declaration.Append(String.Format("DECLARE {0} as {1}{2}", param.ParameterName, param.DbType, Environment.NewLine));
                    //output.Append("SELECT " + param.ParameterName + Environment.NewLine);
                }
                
                args[i] = String.Format("{0}={1}", param.ParameterName, param.Value.ToString());
                if (param.Direction == ParameterDirection.Output)
                    args[i] += " OUTPUT";

                i++;
            }

            return String.Format("{0} {1}", Command.CommandText, String.Join(", ", args));
        }
    }
}
