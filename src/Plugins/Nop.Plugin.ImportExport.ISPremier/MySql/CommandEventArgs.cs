using System;
using System.Collections.Generic;
using System.Text;

namespace underware.MySql
{
    public class CommandEventArgs
    {
        private DbCommandWrapper _command;

        public CommandEventArgs(DbCommandWrapper cmd)
        {
            _command = cmd;
        }

        public DbCommandWrapper Command
        {
            get { return _command; }
        }
    }
}
