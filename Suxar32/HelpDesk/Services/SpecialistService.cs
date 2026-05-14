using System.Collections.Generic;
using System.Data;
using HelpDesk.Database;
using HelpDesk.Models;
using MySql.Data.MySqlClient;

namespace HelpDesk.Services
{
    public class SpecialistService
    {
        public List<SpecialistModel> GetAll()
        {
            var list = new List<SpecialistModel>();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT s.specialist_id, s.user_id, u.full_name, cat.name AS category_name, " +
                "       s.office_number, s.experience_years " +
                "FROM specialists s " +
                "JOIN users u       ON u.user_id = s.user_id " +
                "JOIN categories cat ON cat.category_id = s.category_id " +
                "ORDER BY u.full_name", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new SpecialistModel
                        {
                            SpecialistId    = rd.GetInt32("specialist_id"),
                            UserId          = rd.GetInt32("user_id"),
                            FullName        = rd.GetString("full_name"),
                            CategoryName    = rd.GetString("category_name"),
                            OfficeNumber    = rd.IsDBNull(rd.GetOrdinal("office_number"))
                                                ? "" : rd.GetString("office_number"),
                            ExperienceYears = rd.GetInt32("experience_years")
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>Список специалистов выбранной категории (через процедуру).</summary>
        public DataTable GetByCategory(int categoryId)
        {
            var dt = new DataTable();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand("sp_get_specialist_load", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("p_category_id", categoryId);
                using (var da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
