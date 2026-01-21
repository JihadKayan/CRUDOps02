using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessModels;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DataAccess
{
    public class DbContext
    {
        private static string connectionString;

        public DbContext(IConfiguration configuration)
        {

            connectionString = configuration.GetConnectionString("DefaultConnection").ToString();

        }

        public MessageModel AddUpdateClients(Client clientList)
        {

            IDbConnection _conn = new SqlConnection(connectionString: connectionString);

            _conn.Open();


            var param = new DynamicParameters();
            param.Add("@id", clientList.id);
            param.Add("@fullName", clientList.fullName);
            param.Add("@email", clientList.email);
            param.Add("@phone", clientList.phone);
            param.Add("@address", clientList.address);
            param.Add("@code", clientList.code);


            var result =
                _conn.QueryFirstAsync<MessageModel>("AddUpdateClient", param, commandType: CommandType.StoredProcedure);

            return new MessageModel();
        }

        public List<Client> GetAllClients()
        {
            IDbConnection _conn = new SqlConnection(connectionString: connectionString);
            _conn.Open();
            var result = _conn.Query<Client>("getAllClients", commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public Client GetClientById(int id)
        {
            IDbConnection _conn = new SqlConnection(connectionString: connectionString);
            _conn.Open();
            var param = new DynamicParameters();
            param.Add("@id", id);
            var result = _conn.QueryFirstAsync<Client>("GetClientById", param, commandType: CommandType.StoredProcedure);
            return result.Result;
        }
        public MessageModel deleteClientById(int id)
        {
            IDbConnection _conn = new SqlConnection(connectionString: connectionString);
            _conn.Open();
            var param = new DynamicParameters();
            param.Add("@id", id);
            var result = _conn.QueryFirstAsync<MessageModel>("DeleteClientById", param, commandType: CommandType.StoredProcedure);
            return result.Result;
        }
    }
}
