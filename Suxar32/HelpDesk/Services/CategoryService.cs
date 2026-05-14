using System.Collections.Generic;
using HelpDesk.Database;
using HelpDesk.Models;
using MySql.Data.MySqlClient;

namespace HelpDesk.Services
{
    public class CategoryService
    {
        public List<CategoryModel> GetAll()
        {
            var list = new List<CategoryModel>();
            using (var conn = Db.GetConnection())
            using (var cmd = new MySqlCommand(
                "SELECT category_id, name, description FROM categories ORDER BY name", conn))
            {
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new CategoryModel
                        {
                            CategoryId  = rd.GetInt32("category_id"),
                            Name        = rd.GetString("name"),
                            Description = rd.IsDBNull(rd.GetOrdinal("description"))
                                            ? "" : rd.GetString("description")
                        });
                    }
                }
            }
            return list;
        }
    }
}
