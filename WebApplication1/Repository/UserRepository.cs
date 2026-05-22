using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication1.Interface;
using WebApplication1.Models.Login;

namespace LoginApi.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly IConfiguration _configuration;

        public UserRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Login(LoginRequest request)
        {
            bool isSuccess = false;

            string connectionString =_configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UserLogin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Email", request.Email);

                    cmd.Parameters.AddWithValue("@Password", request.Password);

                    con.Open();

                    isSuccess = Convert.ToBoolean(cmd.ExecuteScalar());
                }
            }

            return isSuccess;
        }

        
    }
}