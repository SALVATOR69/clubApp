 using Npgsql;

namespace GestionActivites.DAL
{
    public class ConnexionDB
    {
        private string constr = "host=localhost;port=5432;" +
                                "username=postgres;password=dai2027;" +
                                "database=dbact";

        public NpgsqlConnection GetConnection()
        {
            NpgsqlConnection con = new NpgsqlConnection(constr);
            con.Open();
            return con;
        }
    }
}
