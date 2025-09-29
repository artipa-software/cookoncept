using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace underware.MySql
{
    public class DataReaderWrapper: IDataReader
    {
        private IDataReader _dr;
 
        public DataReaderWrapper(IDataReader dr)
        {
            _dr = dr;
        }

        public IDataReader InnerDataReader
        {
            get { return _dr; }
        }

        #region Custom Methods

        public string GetString(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? string.Empty : _dr.GetString(columnID);
        }

        public string GetString(string columnName, string empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetString(columnID);
        }

        public string GetString852(string columnName)
        {
            string origString = GetString(columnName);

            Encoding wEnc = Encoding.GetEncoding(1250);
            Encoding dEnc = Encoding.GetEncoding(852);
            Encoding uEnc = Encoding.UTF8;

            byte[] b850 = wEnc.GetBytes(origString);
            byte[] bUTF8 = Encoding.Convert(dEnc, uEnc, b850);

            return uEnc.GetString(bUTF8);
        }

        public int GetInt32(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? 0 : _dr.GetInt32(columnID);
        }

        public int GetInt32(string columnName, int empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetInt32(columnID);
        }

        public long GetInt64(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? 0 : _dr.GetInt64(columnID);
        }

        public long GetInt64(string columnName, long empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetInt64(columnID);
        }

        public byte GetByte(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? (byte)0 : _dr.GetByte(columnID);
        }

        public byte GetByte(string columnName, byte empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetByte(columnID);
        }

        public bool GetBoolean(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? false : _dr.GetBoolean(columnID);
        }

        public bool GetBoolean(string columnName, bool empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetBoolean(columnID);
        }

        public DateTime GetDateTime(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? DateTime.MinValue : _dr.GetDateTime(columnID);
        }

        public DateTime GetDateTime(string columnName, DateTime empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetDateTime(columnID);
        }

        public decimal GetDecimal(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? 0 : _dr.GetDecimal(columnID);
        }

        public decimal GetDecimal(string columnName, decimal empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetDecimal(columnID);
        }

        public float GetFloat(string columnName)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? 0 : _dr.GetFloat(columnID);
        }

        public float GetFloat(string columnName, float empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetFloat(columnID);
        }

        public Guid GetGuid(string columnName, Guid empty)
        {
            int columnID = _dr.GetOrdinal(columnName);
            return _dr.IsDBNull(columnID) ? empty : _dr.GetGuid(columnID);
        }

        #endregion

        #region IDataReader Members

        public void Close()
        {
            _dr.Close();
        }

        public int Depth
        {
            get { return _dr.Depth; }
        }

        public DataTable GetSchemaTable()
        {
            return _dr.GetSchemaTable();
        }

        public bool IsClosed
        {
            get { return _dr.IsClosed; }
        }

        public bool NextResult()
        {
            return _dr.NextResult();
        }

        public bool Read()
        {
            return _dr.Read();
        }

        public int RecordsAffected
        {
            get { return _dr.RecordsAffected; }
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            _dr.Dispose();
        }

        #endregion

        #region IDataRecord Members

        public int FieldCount
        {
            get { return _dr.FieldCount; }
        }

        public bool GetBoolean(int i)
        {
            return _dr.GetBoolean(i);
        }

        public byte GetByte(int i)
        {
            return _dr.GetByte(i);
        }

        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
        {
            return _dr.GetBytes(i, fieldOffset, buffer, bufferoffset, length);
        }

        public char GetChar(int i)
        {
            return _dr.GetChar(i);
        }

        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
        {
            return _dr.GetChars(i, fieldoffset, buffer, bufferoffset, length);
        }

        public IDataReader GetData(int i)
        {
            return _dr.GetData(i); 
        }

        public string GetDataTypeName(int i)
        {
            return _dr.GetDataTypeName(i);
        }

        public DateTime GetDateTime(int i)
        {
            return _dr.GetDateTime(i);
        }

        public decimal GetDecimal(int i)
        {
            return _dr.GetDecimal(i);
        }

        public double GetDouble(int i)
        {
            return _dr.GetDouble(i);
        }

        public Type GetFieldType(int i)
        {
            return _dr.GetFieldType(i);
        }

        public float GetFloat(int i)
        {
            return _dr.GetFloat(i);
        }

        public Guid GetGuid(int i)
        {
            return _dr.GetGuid(i);
        }

        public short GetInt16(int i)
        {
            return _dr.GetInt16(i);
        }

        public int GetInt32(int i)
        {
            return _dr.GetInt32(i);
        }

        public long GetInt64(int i)
        {
            return _dr.GetInt64(i);
        }

        public string GetName(int i)
        {
            return _dr.GetName(i);
        }

        public int GetOrdinal(string name)
        {
            return _dr.GetOrdinal(name);
        }

        public string GetString(int i)
        {
            return _dr.GetString(i);
        }

        public object GetValue(int i)
        {
            return _dr.GetValue(i);
        }

        public int GetValues(object[] values)
        {
            return _dr.GetValues(values);
        }

        public bool IsDBNull(int i)
        {
            return _dr.IsDBNull(i);
        }

        public object this[string name]
        {
            get { return _dr[name]; }
        }

        public object this[int i]
        {
            get { return _dr[i]; }
        }

        #endregion
    }
}
