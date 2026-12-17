using Npgsql;
using GestionActivites.Entities;

namespace GestionActivites.DAL
{
    public class ActiviteDAL
    {
        private NpgsqlConnection con;

        public ActiviteDAL()
        {
            ConnexionDB cnx = new ConnexionDB();
            con = cnx.GetConnection();
        }

        private Activite LireActivite(NpgsqlDataReader dr)
        {
            int id = dr.GetInt32(0);
            string nomcat = dr.GetString(1);
            DateTime datedeb = DateTime.Parse(dr.GetValue(2).ToString());
            DateTime datefin = DateTime.Parse(dr.GetValue(3).ToString());
            return new Activite(id, nomcat, datedeb, datefin);
        }

        public List<Activite> GetAll()
        {
            List<Activite> liste = new List<Activite>();
            string sql = @"select id, nomcat, datedeb, datefin
                           from act.activite
                           order by id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())   
                    {
                        liste.Add(LireActivite(dr));
                    }
                }
            }
            return liste;
        }

        public List<Activite> Rechercher(string texte)
        {
            List<Activite> liste = new List<Activite>();
            string sql = @"select id, nomcat, datedeb, datefin
                           from act.activite
                           where nomcat ilike @nomcat
                           order by id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", "%" + texte + "%");
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(LireActivite(dr));
                    }
                }
            }
            return liste;
        }

        public bool Insert(Activite a)
        {
            string sql = @"insert into act.activite (nomcat, datedeb, datefin)
                           values (@nomcat, @datedeb, @datefin)";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", a.NomCat);
                cmd.Parameters.AddWithValue("@datedeb", a.DateDeb);
                cmd.Parameters.AddWithValue("@datefin", a.DateFin);
                int n = cmd.ExecuteNonQuery();  
                return n > 0;
            }
        }

        public bool Update(Activite a)
        {
            string sql = @"update act.activite
                           set nomcat=@nomcat, datedeb=@datedeb, datefin=@datefin
                           where id=@id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", a.NomCat);
                cmd.Parameters.AddWithValue("@datedeb", a.DateDeb);
                cmd.Parameters.AddWithValue("@datefin", a.DateFin);
                cmd.Parameters.AddWithValue("@id", a.Id);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
        }

        public bool Delete(int id)
        {
            string sql = @"delete from act.activite where id=@id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
        }
    }
}
