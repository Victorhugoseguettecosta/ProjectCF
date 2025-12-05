using Microsoft.AspNetCore.Mvc;
using cafe_boutique.Models;
using MySql.Data.MySqlClient;
using System.Data;
using System.Diagnostics;

namespace cafe_boutique.Controllers
{
    public class LooginController : Controller
    {
        public readonly IConfiguration _configuration;
        public LooginController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetLogin()
        {
            List<Login> Cliente = new List<Login>();
            using (var conn = new MySqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                conn.Open();
                string sql = "Select * from produto ";
                MySqlCommand command = new MySqlCommand(sql, conn);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                conn.Close();
                foreach (DataRow row in dataTable.Rows)
                {
                    Cliente.Add(
                        new Login
                        {
                            Nome = row["NomeCli"].ToString(),
                            CPF = Convert.ToInt64(row["CPF_Cli"]),
                            Tel = Convert.ToInt32(row["Tel"]),
                            Email = row["EmailCli"].ToString(),
                            Senha = row["SenhaCli"].ToString(),
                            Genero = row["Genero"].ToString(),
                            Data_Nasc = Convert.ToInt32(row["Data_Nasc"])
                        }
                    );


                }
                return View(Cliente);
            }
        }
        public IActionResult Editar(int id)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string sql = "select * from produto where Prodid=@Prodid";
            MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Prodid", id);
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            MySqlDataReader reader;
            Login Cliente = new Login();
            reader = command.ExecuteReader();
            while (reader.Read())
            {
                Cliente.CPF = Convert.ToInt64(reader["CPF_Cli"]);
                Cliente.Nome = Convert.ToString(reader["NomeCli"]);
                Cliente.Genero = Convert.ToString(reader["Genero"]);
                Cliente.Tel = Convert.ToInt32(reader["Tel"]);
                Cliente.Senha = Convert.ToString(reader["SenhaCli"]);
                Cliente.Email = Convert.ToString(reader["EmailCli"]);
                Cliente.Data_Nasc = Convert.ToInt32(reader["Data_Nasc"]);

            }

            return View(Cliente);

        }
        [HttpPost]
        public IActionResult Editar(Login Cliente)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string sql = "update produto set Prodnome = @Prodnome,Proddescr=@Proddescr where Prodid=@Prodid";
            MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@NomeCli", Cliente.Nome);
            command.Parameters.AddWithValue("@EmailCli", Cliente.Email);
            command.Parameters.AddWithValue("@SenhaCli", Cliente.Senha);
            command.Parameters.AddWithValue("@Tel", Cliente.Tel);
            command.Parameters.AddWithValue("@Genero", Cliente.Genero);
            command.Parameters.AddWithValue("@CPF_Cli", Cliente.CPF);
            command.Parameters.AddWithValue("@Data_Nasc", Cliente.Data_Nasc);

            command.ExecuteNonQuery();

            return RedirectToAction("Login", "Home");
        }
        [HttpPost]
        public IActionResult Cadastrar(Login Cliente)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string sql = "INSERT INTO produto (Nome, Email, Senha, Tel, Genero, CPF, Data_Nasc) VALUES (@NomeCli, @EmailCli, @SenhaCli, @Tel, @Genero, @CPF_Cli, @Data_Nasc)";
            MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@NomeCli", Cliente.Nome);
            command.Parameters.AddWithValue("@EmailCli", Cliente.Email);
            command.Parameters.AddWithValue("@SenhaCli", Cliente.Senha);
            command.Parameters.AddWithValue("@Tel", Cliente.Tel);
            command.Parameters.AddWithValue("@Genero", Cliente.Genero);
            command.Parameters.AddWithValue("@CPF_Cli", Cliente.CPF);
            command.Parameters.AddWithValue("@Data_Nasc", Cliente.Data_Nasc);
            command.ExecuteNonQuery();

            return RedirectToAction("Login", "Home");
        }

        public IActionResult Deletar(int id)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new MySqlConnection(connectionString);
            connection.Open();

            string sql = "Delete from produto where Prodid = @Prodid";
            MySqlCommand command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@CPF_Cli", id);

            command.ExecuteNonQuery();

            return RedirectToAction("Login", "Home");
        }
    }
}


        