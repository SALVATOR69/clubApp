using System;
using System.Collections.Generic;
using System.Text;
using Npgsql;

namespace clubApp
{
    internal class connection
    {
        private NpgsqlConnection con;
        public connection()
        {
            try
            {
                con = new NpgsqlConnection("Host=localhost;Port=5432;Username=postgres;Password=dai2027;Database=dbclub");
                con.Open();
            }
            catch (Exception ex) { }
        }
    }
}
